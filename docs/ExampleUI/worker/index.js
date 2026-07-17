import { Hono } from 'hono'
import { serveStatic } from 'hono/cloudflare-workers'
const app = new Hono()
// Log basic info for debugging if needed
app.use('*', async (c, next) => {
  console.log(`[${c.req.method}] ${c.req.url}`);
  await next();
})
// Serve static assets from public/ directory
app.use('/*', serveStatic({ root: './public' }))
// Fallback for SPA routing if needed
app.get('*', serveStatic({ path: './public/index.html' }))
export default app