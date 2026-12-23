# Product catalogue and image delivery

`GET /api/products` is the public, read-only catalogue endpoint. It returns active products, their ordered images, and active variants. An optional `category` query parameter filters products without regard to case or surrounding whitespace. Variant responses include price, currency, and an availability flag; internal SKU and exact stock counts are not exposed.

Product records and variants are stored through EF Core in PostgreSQL. Product images are represented by S3 object keys, not filesystem paths. The API builds image URLs from the configured public CDN base URL. The current frontend intentionally continues to use the existing local reference images until a bucket, region, CDN distribution, and product data have been configured. There is no upload endpoint or AWS credential in the frontend.

## Local configuration

Set `ProductImages:PublicBaseUrl` in .NET User Secrets to the public CloudFront base URL (optionally including a path prefix):

```powershell
dotnet user-secrets set "ProductImages:PublicBaseUrl" "https://your-distribution.example.com" --project backend\Fitloom.Api
```

For a deployed API, configure the environment variable `ProductImages__PublicBaseUrl` instead. Do not commit a bucket credential or make the S3 bucket publicly writable; configure CloudFront with private origin access when the storage setup is provisioned.

The API returns an empty product list until product, image, and variant records are added. No prices, stock, or size data are seeded by this change. The EF migration is `20261023000000_AddProductCatalog`; review it and the target database's migration history before applying it. This change does not connect to or update PostgreSQL.

Product creation, image upload, and inventory management are deliberately not exposed through unauthenticated public endpoints. Add those workflows only alongside an authenticated administrative interface.
