// Después de compilar, escribe la landing dentro del HTML para que se lea sin JavaScript (HU-12).
//   dist/index.html  la landing ya escrita: se sirve en "/"
//   dist/app.html    la página vacía: se sirve en las demás rutas (/test, /portal, …)
// Si el hosting manda todas las rutas a index.html también funciona, pero se ve un instante
// la landing antes de la pantalla pedida.
import { readFile, rm, writeFile } from 'node:fs/promises'
import { build } from 'vite'

const temporal = 'node_modules/.tmp/prerender'
const vacio = '<div id="root"></div>'

await build({
  logLevel: 'warn',
  build: { ssr: 'src/prerender.tsx', outDir: temporal, emptyOutDir: true, copyPublicDir: false },
})
const { generarLanding } = await import(`../${temporal}/prerender.js`)

const pagina = await readFile('dist/index.html', 'utf8')
if (!pagina.includes(vacio)) throw new Error(`dist/index.html no tiene ${vacio}`)

const landing = generarLanding()
if (!landing.includes('<h1>')) throw new Error('La landing se generó sin contenido.')

await writeFile('dist/app.html', pagina)
await writeFile('dist/index.html', pagina.replace(vacio, () => `<div id="root">${landing}</div>`))
await rm(temporal, { recursive: true })
console.log('Landing escrita en dist/index.html')
