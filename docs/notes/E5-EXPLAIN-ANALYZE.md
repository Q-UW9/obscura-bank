# Generator

Run once in `obscura db shell` on the **dev** database (never `obscura_test`), on a freshly seeded DB (`obscura db reset`, then start the API).

Inserts 100,000 transfers of 1 piconero: 50,000 alice → bob and 50,000 carol → bob, two per minute, ending at `now()` (about 34.7 days back). That makes 200,000 ledger entries, about 100,000 of them bob's.

- Every transfer is one `-1` / `+1` pair, so each sums to 0 and the deferred trigger accepts the commit. alice and carol each spend 50,000 piconero of their seed balances, so the ledger invariant holds.
- It bypasses the API's lock protocol on purpose: one session, nobody else writing.
- Timestamps are relative to `now()` at run time, and Q4 uses `now()` at query time. Run the plans on the same day as the generator, or Q4's numbers drift.
- Undo: `obscura db reset`.

```sql
-- E5 EXPLAIN study: bulk history in the DEV database only
-- Balanced pairs (the deferred trigger checks them at commit), append-only inserts
-- Bypasses the API's lock protocol on purpose: single session, nobody else writing
DO $$
DECLARE
    alice bigint := (SELECT a.id FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = 'alice@obscura.test');
    bob   bigint := (SELECT a.id FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = 'bob@obscura.test');
    carol bigint := (SELECT a.id FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = 'carol@obscura.test');
    t bigint;
BEGIN
    FOR i IN 1..50000 LOOP
        INSERT INTO transfers (kind, created_at)
            VALUES ('transfer', now() - (50000 - i) * interval '1 minute') RETURNING id INTO t;
        INSERT INTO ledger_entries (transfer_id, account_id, amount) VALUES (t, alice, -1), (t, bob, 1);

        INSERT INTO transfers (kind, created_at)
            VALUES ('transfer', now() - (50000 - i) * interval '1 minute') RETURNING id INTO t;
        INSERT INTO ledger_entries (transfer_id, account_id, amount) VALUES (t, carol, -1), (t, bob, 1);
    END LOOP;
END $$;

-- Fresh statistics for the planner (it decides by estimates)
ANALYZE accounts, transfers, ledger_entries;
```

Count query (result below). B = `bob_account`, cursor C for Q2 = `oldest + 2000`:

```sql
SELECT a.id AS bob_account, min(e.id) AS oldest, max(e.id) AS newest, count(*) AS entries
FROM accounts a JOIN users u ON u.id = a.user_id JOIN ledger_entries e ON e.account_id = a.id
WHERE u.email = 'bob@obscura.test' GROUP BY a.id;
```

# Test number 1 - 200k ledger entries

 bob_account | oldest | newest | entries 
-------------+--------+--------+---------
           3 |      4 | 200006 |  100001
(1 row)

# Four plans

## Q1: Keyset, page 1 (no cursor)

                                                                           QUERY PLAN                                                                            
-----------------------------------------------------------------------------------------------------------------------------------------------------------------
 Limit  (cost=0.42..1.94 rows=21 width=16) (actual time=0.061..0.136 rows=21.00 loops=1)
   Buffers: shared hit=4
   ->  Index Scan Backward using ledger_entries_pkey on ledger_entries e  (cost=0.42..7178.52 rows=99476 width=16) (actual time=0.057..0.124 rows=21.00 loops=1)
         Filter: (account_id = 3)
         Rows Removed by Filter: 20
         Index Searches: 1
         Buffers: shared hit=4
 Planning:
   Buffers: shared hit=16 dirtied=1
 Planning Time: 0.817 ms
 Execution Time: 0.204 ms
(11 rows)

## Q2: Keyset, deep page (cursor near the oldest entry)

                                                                          QUERY PLAN                                                                          
--------------------------------------------------------------------------------------------------------------------------------------------------------------
 Limit  (cost=0.42..2.17 rows=21 width=16) (actual time=0.155..0.187 rows=21.00 loops=1)
   Buffers: shared hit=7
   ->  Index Scan Backward using ledger_entries_pkey on ledger_entries e  (cost=0.42..93.04 rows=1110 width=16) (actual time=0.152..0.175 rows=21.00 loops=1)
         Index Cond: (id < 2004)
         Filter: (account_id = 3)
         Rows Removed by Filter: 21
         Index Searches: 1
         Buffers: shared hit=7
 Planning:
   Buffers: shared hit=3
 Planning Time: 0.474 ms
 Execution Time: 0.255 ms
(12 rows)

## Q3: Offset, the same deep page

                                                                             QUERY PLAN                                                                              
---------------------------------------------------------------------------------------------------------------------------------------------------------------------
 Limit  (cost=7072.02..7073.53 rows=21 width=16) (actual time=25.709..25.712 rows=21.00 loops=1)
   Buffers: shared hit=1981
   ->  Index Scan Backward using ledger_entries_pkey on ledger_entries e  (cost=0.42..7178.52 rows=99476 width=16) (actual time=0.093..22.479 rows=98021.00 loops=1)
         Filter: (account_id = 3)
         Rows Removed by Filter: 98020
         Index Searches: 1
         Buffers: shared hit=1981
 Planning Time: 0.327 ms
 Execution Time: 25.839 ms
(9 rows)

## Q4: The real history query with filters 

- direction = in
- _time context_: one day, ~2 weeks ago

                                                                                QUERY PLAN                                                                                
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
 Limit  (cost=0.72..609.35 rows=21 width=64) (actual time=44.823..44.853 rows=21.00 loops=1)
   Buffers: shared hit=121804
   ->  Nested Loop  (cost=0.72..39706.29 rows=1370 width=64) (actual time=44.821..44.849 rows=21.00 loops=1)
         Buffers: shared hit=121804
         ->  Index Scan Backward using ledger_entries_pkey on ledger_entries e  (cost=0.42..7678.54 rows=49476 width=24) (actual time=0.072..6.620 rows=40329.00 loops=1)
               Filter: ((amount > 0) AND (account_id = 3))
               Rows Removed by Filter: 40328
               Index Searches: 1
               Buffers: shared hit=817
         ->  Memoize  (cost=0.30..0.42 rows=1 width=24) (actual time=0.001..0.001 rows=0.00 loops=40329)
               Cache Key: e.transfer_id
               Cache Mode: logical
               Hits: 0  Misses: 40329  Evictions: 0  Overflows: 0  Memory Usage: 2837kB
               Buffers: shared hit=120987
               ->  Index Scan using transfers_pkey on transfers t  (cost=0.29..0.41 rows=1 width=24) (actual time=0.001..0.001 rows=0.00 loops=40329)
                     Index Cond: (id = e.transfer_id)
                     Filter: ((created_at >= (now() - '15 days'::interval)) AND (created_at < (now() - '14 days'::interval)))
                     Rows Removed by Filter: 1
                     Index Searches: 40329
                     Buffers: shared hit=120987
         SubPlan 1
           ->  Nested Loop  (cost=0.42..9.62 rows=2 width=14) (never executed)
                 Join Filter: (e2.account_id = a2.id)
                 ->  Seq Scan on accounts a2  (cost=0.00..1.04 rows=4 width=22) (never executed)
                 ->  Materialize  (cost=0.42..8.47 rows=2 width=8) (never executed)
                       ->  Index Scan using ledger_entries_transfer_id_idx on ledger_entries e2  (cost=0.42..8.46 rows=2 width=8) (never executed)
                             Index Cond: (transfer_id = e.transfer_id)
                             Filter: (id <> e.id)
                             Index Searches: 0
 Planning:
   Buffers: shared hit=58
 Planning Time: 3.130 ms
 Execution Time: 45.342 ms
(33 rows)

## Q5: The treasury plan

                                                                            QUERY PLAN                                                                             
-------------------------------------------------------------------------------------------------------------------------------------------------------------------
 Limit  (cost=0.42..8.13 rows=1 width=16) (actual time=0.115..0.124 rows=3.00 loops=1)
   Buffers: shared hit=4
   ->  Index Scan Backward using ledger_entries_account_id_idx on ledger_entries e  (cost=0.42..8.13 rows=1 width=16) (actual time=0.111..0.118 rows=3.00 loops=1)
         Index Cond: (account_id = 1)
         Index Searches: 1
         Buffers: shared hit=4
 Planning Time: 0.332 ms
 Execution Time: 0.196 ms
(8 rows)

