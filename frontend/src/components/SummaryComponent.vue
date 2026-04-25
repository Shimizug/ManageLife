<script setup>
import { ref } from 'vue'

const summaryData = ref({
  totalPoint: 5,
  plusPoint: 5,
  minusPoint: 3,
  totalTime: '2時間30分',
  recordCount: 8,
})
</script>

<template>
  <v-card class="pa-0 w-100">
    <v-card-title class="text-h6 text-center main-title"> 今日のサマリー </v-card-title>

    <v-card-text class="pa-2">
      <v-row>
        <!-- ポイント -->
        <v-col cols="12" md="4">
          <v-card class="pa-0 text-center">
            <div class="title-bar neutral-title">今日の合計ポイント</div>
            <div class="value-main">
              {{ summaryData.totalPoint }}
            </div>
          </v-card>

          <v-row no-gutters>
            <v-col cols="6">
              <v-card class="pa-0 text-center">
                <div class="title-bar plus-title">プラス</div>
                <div class="value-sub">+{{ summaryData.plusPoint }}</div>
              </v-card>
            </v-col>

            <v-col cols="6">
              <v-card class="pa-0 text-center">
                <div class="title-bar minus-title">マイナス</div>
                <div class="value-sub">-{{ summaryData.minusPoint }}</div>
              </v-card>
            </v-col>
          </v-row>
        </v-col>

        <!-- 時間 -->
        <v-col cols="12" md="4">
          <v-card class="pa-0 text-center">
            <div class="title-bar neutral-title">今日の合計記録時間</div>
            <div class="value-main">
              {{ summaryData.totalTime }}
            </div>
          </v-card>
        </v-col>

        <!-- 件数 -->
        <v-col cols="12" md="4">
          <v-card class="pa-0 text-center">
            <div class="title-bar neutral-title">今日の記録件数</div>
            <div class="value-main">{{ summaryData.recordCount }}件</div>
          </v-card>
        </v-col>
      </v-row>
    </v-card-text>
  </v-card>
</template>

<style scoped>
.title-bar {
  color: #fff;
  font-weight: 600;
  padding: 8px;
}

.main-title {
  background-color: #1e293b;
  color: #fff;
  border-radius: 4px;
}

.value-main {
  font-size: 36px;
  font-weight: bold;
  padding: 24px 0;
  color: #1e293b;
}

.value-sub {
  font-size: 20px;
  font-weight: bold;
  padding: 16px 0;
  color: #1e293b;
}

.plus-title {
  background-color: #0891b2;
}

.minus-title {
  background-color: #f97316;
}

.neutral-title {
  background-color: #64748b;
}
</style>
