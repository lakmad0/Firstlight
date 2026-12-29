\set ON_ERROR_STOP on
\getenv password API_DB_PASSWORD

SELECT 'CREATE ROLE firstlight_api'
WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'firstlight_api')
\gexec

ALTER ROLE firstlight_api LOGIN NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE PASSWORD :'password';
GRANT firstlight_app TO firstlight_api;
