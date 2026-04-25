<template>
  <v-container class="fill-height d-flex align-center justify-center">
    <v-card width="400" class="pa-4">
      <v-card-title class="text-h6 text-center">ログイン</v-card-title>
      <v-card-text>
        <v-form v-model="form">
          <v-row>
            <v-text-field
              label="メールアドレス"
              v-model="mailAddress"
              :rules="[rules.required, rules.maxLength(255), rules.email]"
              placeholder="john@example.com"
              prepend-inner-icon="mdi-email-outline"
              hide-details="auto"
              clearable
              dense
              type="email"
              class="mb-3"
            />
          </v-row>
          <v-row>
            <v-text-field
              label="パスワード"
              v-model="password"
              :rules="[rules.required, rules.password, rules.passwordStrong]"
              :type="showPassword ? 'text' : 'password'"
              prepend-inner-icon="mdi-lock-outline"
              :append-inner-icon="showPassword ? 'mdi-eye' : 'mdi-eye-off'"
              @click:append-inner="showPassword = !showPassword"
              hide-details="auto"
              clearable
              dense
              class="mb-3"
            />
          </v-row>
          <v-row>
            <v-btn
              class="mx-auto"
              color="primary"
              :disabled="!form"
              hide-details="auto"
              :loading="loading"
              @click="onLogin"
            >
              ログイン
            </v-btn>
          </v-row>
          <v-row>
            <v-col class="text-center">
              TODO 登録
              <!-- <router-link to="/register">アカウントをお持ちでない方はこちら</router-link> -->
            </v-col>
          </v-row>
          <v-row>
            <v-col class="text-center">
              TODO パスワードリセット
              <!-- <router-link to="/forgot-password">パスワードをお忘れの方はこちら</router-link> -->
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
    </v-card>
  </v-container>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { apiClient } from '@/api/apiClient'
import { useRouter } from 'vue-router'

const form = ref(false)
const loading = ref(false)
const mailAddress = ref('')
const password = ref('')
const showPassword = ref(false)
const router = useRouter()

const rules = {
  required: (value: string) => !!value || '必須項目です',
  maxLength: (max: number) => (value: string) =>
    !value || value.length <= max || `${max}文字以内で入力してください`,
  email: (v: string) =>
    !v || /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(v) || '正しいメールアドレスを入力してください',
  password: (v: string) => !v || (v.length >= 8 && v.length <= 20) || '8〜20文字で入力してください',
  passwordStrong: (v: string) =>
    !v || /^(?=.*[a-zA-Z])(?=.*\d)[A-Za-z\d]+$/.test(v) || '英字と数字を含めてください',
}

const onLogin = async () => {
  if (!form.value) return

  loading.value = true

  try {
    const response = await apiClient.post('/login', {
      mailAddress: mailAddress.value,
      password: password.value,
    })

    const token = response.data.token

    localStorage.setItem('token', token)
    router.push('/home')
  } catch (error) {
    alert('メールアドレスまたはパスワードが正しくありません')
  } finally {
    loading.value = false
  }
}
</script>
