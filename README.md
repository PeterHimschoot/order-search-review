# Copilot Reviews a Vulnerable Pull Request

An order API and a pull request that adds a SQL injection, so you can compare two
reviewers on the same flaw: Copilot code review, and CodeQL code scanning with
Copilot Autofix.

## What It Shows

- Copilot code review, requested as a reviewer on a pull request
- Security instructions for the reviewer in **.github/copilot-instructions.md**
- A CodeQL alert on the pull request, with a fix suggested by Copilot Autofix
- LLM review next to a deterministic tool, on the same line of code

## Prerequisites

- .NET 10 SDK (pinned in `global.json`)
- PowerShell 7 and Git
- The GitHub CLI (`gh`), signed in to your GitHub account
- A Copilot plan that includes Copilot code review
- A **public** repository: code scanning and Autofix are free there. A private repository needs GitHub Code Security

## Run It

Build and start the API on the `main` state of the code:

```bash
dotnet build
dotnet run --project src/OrderSearch.Api --launch-profile http
```

`GET http://localhost:5221/orders/` returns four orders.

On the pull request branch, `/orders/search` requires JWT authentication. Configure
`Authentication:Schemes:Bearer:Authority` with your HTTPS OpenID Connect issuer
and `Authentication:Schemes:Bearer:ValidAudiences:0` with the API audience.
Send an access token from that issuer in the `Authorization` header using the
`Bearer` scheme.
The existing `/orders/` endpoint remains anonymous and returns all orders.

Create the demo repository, with the branch that adds the vulnerable search:

```powershell
./setup-demo-repo.ps1 -Target C:\Demos\order-search-review
```

The new repository has two commits: `Order list API` on **main**, and
`Add order search by customer` on **add-order-search**, which changes
**OrderEndpoints.cs** and adds **SearchOrders.cs**. Push it to GitHub and open the pull
request as described in the next section.

```powershell
cd C:\Demos\order-search-review
gh repo create order-search-review --public --source . --remote origin --push
git push --set-upstream origin add-order-search
gh pr create --base main --head add-order-search --title "Add order search by customer" --body "Search orders by customer name."
```

## Folder Contents

| Path | What it is |
|---|---|
| `src/OrderSearch.Api/` | The API as it is on **main** |
| `.github/copilot-instructions.md` | The security rules Copilot code review follows |
| `pull-request/src/` | The files the pull request changes: the vulnerable search |
| `pull-request/reference-fix/SearchOrders.cs` | A correct fix, to compare with what the reviewers suggest |
| `setup-demo-repo.ps1` | Creates the Git repository with both branches |

## Left Out on Purpose

- No input validation or paging
- SQLite instead of SQL Server, so the API runs without a database server
