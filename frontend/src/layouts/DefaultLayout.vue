<template>
  <v-app>
    <v-app-bar color="primary">
      <v-app-bar-title>アプリ名</v-app-bar-title>
    </v-app-bar>

    <v-navigation-drawer>
      ナビメニュー
    </v-navigation-drawer>

    <v-main>
      <router-view />
    </v-main>
  </v-app>
</template>