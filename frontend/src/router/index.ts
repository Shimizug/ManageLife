import { createRouter, createWebHistory } from 'vue-router'
import { routes } from 'vue-router/auto-routes'

// レイアウト
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import AuthLayout from '@/layouts/AuthLayout.vue'

// 画面
import LoginView from '@/pages/login.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      redirect: '/login',
      component: AuthLayout,
      children: [
        {
          path: '',
          component: LoginView,
        },
      ],
    },
    {
      path: '/',
      component: DefaultLayout,
      children: [...routes],
    },
  ],
})

export default router
