/**
 * main.ts
 *
 * Bootstraps Vuetify and other plugins then mounts the App`
 */

// Composables
import { createApp } from 'vue'

// Plugins
import { registerPlugins } from '@/plugins'

// Components
import App from './App.vue'

// Styles
import '@mdi/font/css/materialdesignicons.css'
import '@fontsource/roboto'

// Router
import router from './router'
import vuetify from './plugins/vuetify'

const app = createApp(App)
app.use(vuetify)
app.use(router)

registerPlugins(app)

app.mount('#app')
