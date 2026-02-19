# Reflection

## How Copilot assisted me
Copilot helped me wire up the client and server quickly by scaffolding the API calls, deserialization, and the nested product view. It suggested clean patterns for `HttpClient` usage, cancellation tokens, and error handling, which I then reused across pages. It also guided the structure of the JSON responses on the server so the client models aligned with the payload shape for both flat and nested product data.

## Challenges I encountered and how Copilot helped
During debugging, I hit a startup failure around CORS middleware. Copilot pointed out the missing service registration and showed the correct order to add `AddCors` and `UseCors`, which resolved the `ICorsService` exception immediately. When I needed to reduce redundant requests, it helped consolidate the client logic into a small API client that caches in-flight requests and shares error handling, which reduced duplicate calls between pages.

For performance, Copilot recommended adding in-memory caching on the server with `IMemoryCache` and a short TTL. It then helped refactor the server endpoints so the cache setup and product data were defined once and reused, keeping the endpoints lean. This made the code easier to maintain while reducing repeated allocations and server work.

## What I learned about using Copilot effectively
One thing is to describe your requirements or problem explicitly. For example, paste the instructions or error messages so that Copilot can find the exact solution. The other is to give it the right context, such as referring the correct file or directory.