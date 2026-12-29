<script setup lang="ts">
import { ref } from 'vue';
import type { LoginDto } from '@/types/api';

defineProps<{
  bladLogowania: string;
}>();

const emit = defineEmits<{
  login: [payload: LoginDto];
  openReset: [initialLogin: string];
  openRegister: [];
}>();

const login = ref('');
const haslo = ref('');

function wypelnijDemo(demoLogin: string, demoHaslo: string) {
  login.value = demoLogin;
  haslo.value = demoHaslo;
}

function submit() {
  emit('login', { login: login.value, haslo: haslo.value });
}
</script>

<template>
  <div class="card" style="max-width: 440px; margin: 70px auto">
    <h2>Logowanie – System Bank Żywności</h2>
    <form class="form-grid" @submit.prevent="submit">
      <div>
        <label>Login</label>
        <input
          v-model="login"
          placeholder="np. koordynator, magazynier, caritas"
          required
        />
      </div>
      <div>
        <label>Hasło</label>
        <input
          v-model="haslo"
          type="password"
          placeholder="Hasło"
          required
        />
      </div>
      <button type="submit">Zaloguj się</button>
      <button
        type="button"
        class="btn-outline"
        @click="emit('openReset', login)"
      >
        Przypomnij hasło
      </button>
      <button
        type="button"
        class="btn-outline"
        @click="emit('openRegister')"
      >
        Formularz utworzenia konta
      </button>
      <p v-if="bladLogowania" class="error">{{ bladLogowania }}</p>
    </form>

    <div class="demo-accounts">
      <p><strong>Konta demonstracyjne (Prototyp #1):</strong></p>
      <div class="actions-row">
        <button
          type="button"
          class="btn-sm btn-outline"
          @click="wypelnijDemo('koordynator', 'koord123')"
        >
          Koordynator
        </button>
        <button
          type="button"
          class="btn-sm btn-outline"
          @click="wypelnijDemo('magazynier', 'magazyn123')"
        >
          Magazynier
        </button>
        <button
          type="button"
          class="btn-sm btn-outline"
          @click="wypelnijDemo('caritas', 'caritas123')"
        >
          Organizacja (Caritas)
        </button>
      </div>
    </div>
  </div>
</template>
