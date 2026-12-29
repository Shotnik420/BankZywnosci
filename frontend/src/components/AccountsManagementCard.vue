<script setup lang="ts">
import { ref, watch } from 'vue';
import type { EdycjaKontaDto, KontoUzytkownikaDto, RolaUzytkownika } from '@/types/api';

const props = defineProps<{
  konta: KontoUzytkownikaDto[];
}>();

const emit = defineEmits<{
  save: [login: string, payload: EdycjaKontaDto];
}>();

const wybranyLogin = ref('');
const login = ref('');
const nazwaOrganizacji = ref('');
const rola = ref<RolaUzytkownika>('Organizacja');
const haslo = ref('');

function wybierzKonto() {
  const konto = props.konta.find((item) => item.login === wybranyLogin.value);
  if (!konto) return;

  login.value = konto.login;
  nazwaOrganizacji.value = konto.nazwaOrganizacji;
  rola.value = konto.rola;
  haslo.value = '';
}

watch(
  () => props.konta,
  (konta) => {
    if (konta.length === 0) {
      wybranyLogin.value = '';
      login.value = '';
      nazwaOrganizacji.value = '';
      haslo.value = '';
      return;
    }

    if (!konta.some((konto) => konto.login === wybranyLogin.value)) {
      wybranyLogin.value = konta[0].login;
    }
    wybierzKonto();
  },
  { immediate: true },
);

function submit() {
  if (!wybranyLogin.value) return;

  emit('save', wybranyLogin.value, {
    login: login.value.trim(),
    nazwaOrganizacji: nazwaOrganizacji.value.trim(),
    rola: rola.value,
    haslo: haslo.value || null,
  });
}
</script>

<template>
  <div class="card">
    <h2>Zarządzanie kontami</h2>

    <p v-if="konta.length === 0" class="muted">Brak kont do wyświetlenia.</p>

    <form v-else class="form-grid account-management-form" @submit.prevent="submit">
      <div>
        <label for="konto-do-edycji">Wybierz konto</label>
        <select
          id="konto-do-edycji"
          v-model="wybranyLogin"
          required
          @change="wybierzKonto"
        >
          <option v-for="konto in konta" :key="konto.login" :value="konto.login">
            {{ konto.login }} — {{ konto.nazwaOrganizacji }} ({{ konto.rola }})
          </option>
        </select>
      </div>

      <div>
        <label for="konto-nazwa">Nazwa / organizacja</label>
        <input id="konto-nazwa" v-model="nazwaOrganizacji" required />
      </div>

      <div>
        <label for="konto-rola">Rola</label>
        <select id="konto-rola" v-model="rola" required>
          <option value="Koordynator">Koordynator</option>
          <option value="Magazynier">Magazynier</option>
          <option value="Organizacja">Organizacja</option>
        </select>
      </div>

      <div>
        <label for="konto-login">Login</label>
        <input id="konto-login" v-model="login" required />
      </div>

      <div>
        <label for="konto-haslo">Nowe hasło (opcjonalnie)</label>
        <input
          id="konto-haslo"
          v-model="haslo"
          type="password"
          minlength="8"
          autocomplete="new-password"
          placeholder="Pozostaw puste, aby nie zmieniać"
        />
      </div>

      <button type="submit">Zapisz</button>
    </form>
  </div>
</template>
