# Flowcode CPP - Cloudflare Worker & Workflows Template

A production-ready template for building high-performance web applications using Hono, Vanilla JavaScript, and Cloudflare Workers.

[cloudflarebutton]

## Overview

This project provides a streamlined boilerplate for developers looking to leverage the Cloudflare ecosystem. It combines the speed of the Hono web framework with the global scale of Cloudflare Workers and the simplicity of vanilla frontend development.

## Features

- **Hono Framework**: Lightweight, fast, and middleware-rich web framework for Cloudflare Workers.
- **Static Asset Hosting**: Built-in support for serving frontend assets directly from the Worker.
- **Type-Safe Development**: Configured with TypeScript for both backend logic and build scripts.
- **Vanilla Frontend**: Clean HTML/CSS/JS structure in the `public` directory for maximum performance and zero build-step complexity on the client side.
- **Optimized Tooling**: Utilizes `bun` for fast package management and task execution.
- **Production Ready**: Pre-configured with ESLint, Wrangler settings, and modern compatibility dates.

## Tech Stack

- **Runtime**: [Cloudflare Workers](https://workers.cloudflare.com/)
- **Web Framework**: [Hono](https://hono.dev/)
- **Package Manager**: [Bun](https://bun.sh/)
- **Deployment Tool**: [Wrangler](https://developers.cloudflare.com/workers/wrangler/)
- **Language**: TypeScript / JavaScript

## Getting Started

### Prerequisites

Ensure you have [Bun](https://bun.sh/) installed on your local machine.

### Installation

1. Clone the repository
2. Install dependencies:
   ```bash
   bun install
   ```

### Local Development

Start the development server with:

```bash
bun run dev
```

This will launch the Wrangler development server, allowing you to preview your application at `http://localhost:8787`.

## Project Structure

- `public/`: Static assets including `index.html`, `styles.css`, and `app.js`.
- `worker/`: Cloudflare Worker entry point using Hono.
- `scripts/`: Development and utility scripts.
- `wrangler.jsonc`: Cloudflare Workers configuration file.

## Deployment

### Manual Deployment

To deploy your application to Cloudflare Workers, run:

```bash
bun run deploy
```

### Direct Deploy

Click the button below to deploy this project directly to your Cloudflare account:

[cloudflarebutton]

## Scripts

- `bun run dev`: Starts the local development environment.
- `bun run build`: Bundles the worker for production.
- `bun run deploy`: Deploys the worker to Cloudflare.
- `bun run lint`: Runs ESLint to check for code quality issues.

## Best Practices Included

- **Security**: Strict configuration for Cloudflare assets.
- **Performance**: Minimal dependencies and efficient static file serving.
- **Maintainability**: Clear separation between frontend assets and backend logic.
- **Scalability**: Designed to run on Cloudflare's global edge network.