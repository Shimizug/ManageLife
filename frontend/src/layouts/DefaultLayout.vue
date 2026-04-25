<script setup>
import { ref } from 'vue'

const drawer = ref(true)

// todo: ユーザ名はAPIから取得するようにする
const userName = ref('テストユーザ')

const toggleDrawer = () => {
  drawer.value = !drawer.value
}
</script>

<template>
  <v-app>
    <v-app-bar dense elevate-on-scroll color="primary">
      <v-app-bar-nav-icon @click="toggleDrawer" />

      <v-app-bar-title to="/home">ManageLife</v-app-bar-title>

      <v-spacer />

      <div class="user-name">
        {{ userName }}
      </div>
      <v-menu bottom left>
        <template #activator="{ props }">
          <v-btn icon v-bind="props">
            <v-icon>mdi-account-circle</v-icon>
          </v-btn>
        </template>
        <v-list>
          <v-list-item title="プロフィール" to="/profile" prepend-icon="mdi-account" />
          <v-list-item title="設定" to="/settings" prepend-icon="mdi-cog" />
          <v-list-item title="ログアウト" to="/login" prepend-icon="mdi-logout" />
        </v-list>
      </v-menu>
    </v-app-bar>

    <v-navigation-drawer v-model="drawer">
      <v-list nav>
        <v-list-item title="ホーム" to="/home" prepend-icon="mdi-home" />
        <v-list-item title="行動記録" to="/action-record" prepend-icon="mdi-timer" />
        <v-list-item title="行動一覧" to="/actions" prepend-icon="mdi-format-list-checks" />
        <v-list-item title="分析" to="/analysis" prepend-icon="mdi-chart-pie" />
        <v-list-item title="ご褒美" to="/rewards" prepend-icon="mdi-gift" />
        <v-list-item title="行動管理" to="/action-master" prepend-icon="mdi-cog" />
      </v-list>
    </v-navigation-drawer>

    <v-main>
      <router-view />
    </v-main>
  </v-app>
</template>

<style scoped>
.user-name {
  padding-right: 16px;
  font-weight: 500;
}
</style>
