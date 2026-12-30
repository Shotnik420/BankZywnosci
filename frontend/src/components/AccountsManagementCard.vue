<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import type { EdycjaKontaDto, KontoUzytkownikaDto, RolaUzytkownika } from '@/types/api';

const props = defineProps<{
  konta: KontoUzytkownikaDto[];
  selectedLogin: string;
}>();

const emit = defineEmits<{
  'update:selectedLogin': [login: string];
  save: [login: string, payload: EdycjaKontaDto];
  createOrganization: [];
  delete: [login: string];
}>();

const wybranyLogin = computed({
  get: () => props.selectedLogin,
  set: (login: string) => emit('update:selectedLogin', login),
});
const login = ref('');
const nazwaOrganizacji = ref('');
const rola = ref<RolaUzytkownika>('Organizacja');
const haslo = ref('');

function wybierzKonto(loginKonta: string) {
  const konto = props.konta.find((item) => item.login === loginKonta);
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
      if (props.selectedLogin) emit('update:selectedLogin', '');
      login.value = '';
      nazwaOrganizacji.value = '';
      haslo.value = '';
      return;
    }

    if (!konta.some((konto) => konto.login === props.selectedLogin)) {
      emit('update:selectedLogin', konta[0].login);
      return;
    }
    wybierzKonto(props.selectedLogin);
  },
  { immediate: true },
);

watch(
  () => props.selectedLogin,
  (loginKonta) => {
    if (loginKonta) wybierzKonto(loginKonta);
  },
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

function usunWybraneKonto() {
  const konto = props.konta.find((item) => item.login === wybranyLogin.value);
  if (!konto) return;

  const potwierdzenie = window.confirm(
    `Czy na pewno usunąć konto „${konto.nazwaOrganizacji}”? Historia zapotrzebowań pozostanie w systemie.`,
  );
  if (potwierdzenie) emit('delete', konto.login);
}
</script>

<template>
  <div class="card">
    <h2>Zarządzanie kontami</h2>

    <p v-if="konta.length === 0" class="muted">Brak kont do wyświetlenia.</p>

    <form v-else class="form-grid account-management-form" @submit.prevent="submit">
      <div>
        <label for="konto-do-edycji">Wybierz konto</label>
        <select id="konto-do-edycji" v-model="wybranyLogin" required>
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

      <div class="account-management-actions">
        <button type="submit">Zapisz</button>
        <button type="button" class="btn-info" @click="emit('createOrganization')">
          Dodaj konto
        </button>
        <button type="button" class="btn-danger" @click="usunWybraneKonto">
          Usuń konto
        </button>
      </div>
    </form>
  </div>
</template>
