<script setup>
import { ref } from 'vue'
const actions = ref([
  { id: 1, name: '勉強', type: 'timer', icon: 'mdi-book' },
  { id: 2, name: '運動', type: 'check', icon: 'mdi-run' },
  { id: 3, name: '水', type: 'count', icon: 'mdi-cup-water' },
  { id: 4, name: 'スマホ', type: 'count', icon: 'mdi-cellphone' },
])
const handleAction = (action) => {
  if (action.type === 'timer') {
    console.log('タイマー開始', action.name)
  } else if (action.type === 'check') {
    console.log('チェック', action.name)
  } else if (action.type === 'count') {
    console.log('+1', action.name)
  }
}
</script>
<template>
  <v-card class="pa-0 w-100 h-100">
    <v-card-title class="text-h6 text-center main-title"> クイック行動 </v-card-title>
    <v-card-text class="pa-2">
      <v-row dense>
        <v-col v-for="action in actions" :key="action.id" cols="6">
          <v-btn class="action-btn mt-2" block @click="handleAction(action)">
            <v-icon class="mr-1">{{ action.icon }}</v-icon>
            {{ action.name }}
          </v-btn>
        </v-col>
      </v-row>
    </v-card-text>
  </v-card>
</template>
<style scoped>
.main-title {
  background-color: #1e293b;
  color: #fff;
}
.action-btn {
  height: 52px;
  font-weight: 600;
}
</style>
