-- Initialization script to create required databases on first container start
-- 'ordermanagement' is created via POSTGRES_DB; create 'keycloak' explicitly
CREATE DATABASE keycloak OWNER postgres;