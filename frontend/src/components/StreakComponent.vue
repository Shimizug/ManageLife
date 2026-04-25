<script lang="ts" setup>
import { ref } from 'vue'

const streakData = ref({
  currentStreakDays: 3,
  bestStreakDays: 7,
  isRecordedToday: false,
})
</script>

<template>
  <v-card class="pa-0 w-100 h-100">
    <v-card-title class="text-h6 text-center main-title"> 連続記録日数 </v-card-title>
    <v-card-text class="pa-3 text-center content">
      <div class="streak-main">
        <span class="streak-number">{{ streakData.currentStreakDays }}</span>
        <span class="streak-unit">日</span>
      </div>
      <div class="streak-label">連続で記録中</div>
      <v-row dense class="mt-2">
        <v-col cols="6">
          <v-card variant="outlined" class="pa-2 sub-card">
            <div class="label">最高記録</div>
            <div class="value">{{ streakData.bestStreakDays }}日</div>
          </v-card>
        </v-col>
        <v-col cols="6">
          <v-card variant="outlined" class="pa-2 sub-card">
            <div class="label">今日の記録</div>
            <div class="value">
              {{ streakData.isRecordedToday ? '済' : '未' }}
            </div>
          </v-card>
        </v-col>
      </v-row>
    </v-card-text>
  </v-card>
</template>
<style scoped>
.main-title {
  background-color: #1e293b;
  color: #fff;
  padding: 8px;
}
.content {
  min-height: 128px;
}
.streak-main {
  line-height: 1;
}
.streak-number {
  font-size: 44px;
  font-weight: 700;
  color: #1e293b;
}
.streak-unit {
  font-size: 28px;
  font-weight: 700;
  color: #1e293b;
}
.streak-label {
  margin-top: 2px;
  font-size: 14px;
}
.sub-card {
  min-height: 58px;
}
.label {
  color: #64748b;
  font-size: 13px;
  line-height: 1.2;
}
.value {
  font-size: 22px;
  font-weight: 700;
  color: #1e293b;
  line-height: 1.1;
}
</style>
