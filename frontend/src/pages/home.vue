<script setup>
import Summary from '@/components/SummaryComponent.vue'
import Timer from '@/components/TimerComponent.vue'
import Streak from '@/components/StreakComponent.vue'
import ActionQuickList from '@/components/ActionQuickListComponent.vue'
</script>

<template>
  <v-container fluid class="pa-2">
    <v-row dense>
      <v-col cols="12">
        <Summary />
      </v-col>
      <v-col cols="12">
        <Timer />
      </v-col>
      <v-col cols="6">
        <Streak />
      </v-col>
      <v-col cols="6">
        <ActionQuickList />
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>
.home {
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 0px;
  margin: 0px;
}
</style>
