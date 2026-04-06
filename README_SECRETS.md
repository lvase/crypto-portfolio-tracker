# Secrets setup

This project keeps secrets out of git.

## Local development

1. Copy `.env.example` to `.env` in the repo root.
2. Fill in your real values.
3. Keep `.env` untracked.

Alternatively, for ASP.NET Core local development, you can store the same values in user secrets for `CryptoPortfolioTracker.Web`.

## Keys used by the app

- `ConnectionStrings:DefaultConnection`
- `CryptoApiKey`
- `Stripe:SecretKey`
- `Stripe:PublishableKey`
