<script setup>
import { ref, computed, onUnmounted } from 'vue'
const elapsedSeconds = ref(0)
const timerId = ref(null)
const isRunning = ref(false)
const displayTime = computed(() => {
  const hours = Math.floor(elapsedSeconds.value / 3600)
  const minutes = Math.floor((elapsedSeconds.value % 3600) / 60)
  const seconds = elapsedSeconds.value % 60
  return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`
})
const startTimer = () => {
  if (isRunning.value) return
  isRunning.value = true
  timerId.value = setInterval(() => {
    elapsedSeconds.value++
  }, 1000)
}
const stopTimer = () => {
  if (timerId.value) {
    clearInterval(timerId.value)
    timerId.value = null
  }
  isRunning.value = false
}
const resetTimer = () => {
  stopTimer()
  elapsedSeconds.value = 0
}
onUnmounted(() => {
  stopTimer()
})
</script>
<template>
  <v-card class="pa-0 w-100">
    <v-card-title class="text-h6 text-center main-title"> 進行中タイマー </v-card-title>
    <v-card-text class="pa-4 text-center">
      <div class="timer-display">
        {{ displayTime }}
      </div>
      <div class="mt-4">
        <v-btn color="primary" class="mr-2" @click="startTimer"> 開始 </v-btn>
        <v-btn color="warning" class="mr-2" @click="stopTimer"> 停止 </v-btn>
        <v-btn variant="outlined" @click="resetTimer"> リセット </v-btn>
      </div>
    </v-card-text>
  </v-card>
</template>
<style scoped>
.main-title {
  background-color: #1e293b;
  color: #fff;
}
.timer-display {
  font-size: 48px;
  font-weight: 700;
  color: #1e293b;
}
</style>
