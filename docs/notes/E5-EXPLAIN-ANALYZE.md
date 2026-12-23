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

