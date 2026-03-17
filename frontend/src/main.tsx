import React from "react";
import ReactDOM from "react-dom/client";
import App from "./App";

import { MsalProvider } from "@azure/msal-react";
import { msalInstance } from "./auth/msalConfig";

async function bootstrap() {
    await msalInstance.initialize();

    await msalInstance.handleRedirectPromise().then((response) => {
        if (response?.account) {
            msalInstance.setActiveAccount(response.account);
        } else {
            const accounts = msalInstance.getAllAccounts();
            if (accounts.length > 0) {
                msalInstance.setActiveAccount(accounts[0]);
            }
        }
    });

    ReactDOM.createRoot(document.getElementById("root")!).render(
        <React.StrictMode>
            <MsalProvider instance={msalInstance}>
                <App />
            </MsalProvider>
        </React.StrictMode>
    );
}

bootstrap();