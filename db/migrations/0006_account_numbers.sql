-- 0006: public account numbers - E4
-- Transfer recipients are identified by a random, check-charactered number, never by email or id
-- Generated in C# only (AccountNumber) - no SQL copy of the algorithm
-- No backfill (agreed 07.12): refuses to run if user accounts already exist
--   dev DB  -> reset once, the seed recreates the demo users
--   test DB -> empty when migrations run

-- Guard: fails the whole migration (one transaction) before anything changes
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM accounts WHERE kind = 'user') THEN
        RAISE EXCEPTION '0006 cannot backfill account numbers - reset the dev database first';
    END IF;
END $$;

ALTER TABLE accounts
    ADD COLUMN number text NULL,
    ADD CONSTRAINT accounts_number_unique UNIQUE (number),
    -- User accounts have a number, the treasury has none
    ADD CONSTRAINT accounts_kind_number   CHECK ((kind = 'user') = (number IS NOT NULL)),
    -- Only the canonical form is stored: 13 Crockford Base32 characters, uppercase, no dashes
    -- The check character itself is verified in C#
    ADD CONSTRAINT accounts_number_format CHECK (number ~ '^[0-9A-HJKMNP-TV-Z]{13}$');