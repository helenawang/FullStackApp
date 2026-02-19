# FullStackApp

## Overview
FullStackApp is a simple .NET full-stack sample with a Blazor WebAssembly client and a minimal API server. The client fetches product data from the server and displays both a flat list and a nested list with categories.

## Reflection

### How Copilot assisted me
Copilot helped me wire up the client and server quickly by scaffolding the API calls, deserialization, and the nested product view. It suggested clean patterns for `HttpClient` usage, cancellation tokens, and error handling, which I then reused across pages. It also guided the structure of the JSON responses on the server so the client models aligned with the payload shape for both flat and nested product data.

### Challenges I encountered and how Copilot helped
During debugging, I hit a startup failure around CORS middleware. Copilot pointed out the missing service registration and showed the correct order to add `AddCors` and `UseCors`, which resolved the `ICorsService` exception immediately. When I needed to reduce redundant requests, it helped consolidate the client logic into a small API client that caches in-flight requests and shares error handling, which reduced duplicate calls between pages.

For performance, Copilot recommended adding in-memory caching on the server with `IMemoryCache` and a short TTL. It then helped refactor the server endpoints so the cache setup and product data were defined once and reused, keeping the endpoints lean. This made the code easier to maintain while reducing repeated allocations and server work.

### What I learned about using Copilot effectively
One thing is to describe your requirements or problem explicitly. For example, paste the instructions or error messages so that Copilot can find the exact solution. The other is to give it the right context, such as referring the correct file or directory.

## Features
- Blazor WebAssembly client UI
- Minimal API server endpoints
- Client-side error handling and request timeouts
- Client-side caching to reduce redundant calls
- Server-side in-memory caching to reduce load

## How it works
### Client
- `GET /api/products` renders a flat product list.
- `GET /api/products-nested` renders products with nested category data.
- Pages:
  - `/fetchproducts`
  - `/fetchproducts-nested`

### Server
- `GET /api/products` returns a flat list of products.
- `GET /api/products-nested` returns products with nested categories.
- CORS is enabled to allow the client to call the API during development.
- Responses are cached in memory for a short TTL.

## Running the app
In two terminals:

```bash
cd ServerApp

dotnet watch run
```

```bash
cd ClientApp

dotnet watch run
```

Then open the client URL printed in the ClientApp terminal and navigate to the pages above.

## What Copilot helped with
- Scaffolding the API call logic and JSON deserialization on the client.
- Adding error handling for timeouts, network failures, and invalid JSON.
- Building a shared API client to reduce redundant requests.
- Creating the nested product page and aligning models with the API shape.
- Fixing CORS startup errors by registering and applying middleware correctly.
- Adding server-side caching and refactoring repeated server logic.

## Notes
- Replace hard-coded API URLs with configuration if deploying to a different host.
- For production, tighten CORS to specific origins and consider distributed caching.
