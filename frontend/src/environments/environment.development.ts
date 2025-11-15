export const environment = {
  production: false,
  apiUrl: 'http://localhost:5283/api',
  keycloak: {
    issuer: 'http://localhost:8080/realms/OMS-Realm',
    realm: 'OMS-Realm',
    clientId: 'oms-frontend'
  }
};
