# Chubb Claims frontend

Angular demo workspace for the claimant, claim staff, and manager APIs.

## Run locally

1. Start the backend at `http://localhost:5132` (from `ChubbClaims/ChubbClaimsBackend/ChubbClaimsBackend`, run `dotnet run --launch-profile http`).
2. From this folder, install dependencies with `npm install` and start Angular with `npm start`.
3. Open `http://localhost:4200`. Use the account selector in the top bar to switch between Jane Doe (claimant), Alex Lee or Sam Patel (staff), and Morgan Chen (manager).

The Angular development server proxies `/api` to the backend, avoiding browser CORS setup during local development. The backend database must be configured and available for the API to respond.
