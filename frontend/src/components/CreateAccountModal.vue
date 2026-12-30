<script setup lang="ts">
import { ref, watch } from 'vue';
import { api, ApiError } from '@/api/client';

const props = defineProps<{
  open: boolean;
}>();

const emit = defineEmits<{
  close: [];
}>();

const nazwaOrganizacji = ref('');
const login = ref('');
const email = ref('');
const haslo = ref('');
const powtorzHaslo = ref('');
const blad = ref('');
const wyslane = ref(false);
const ladowanie = ref(false);
const komunikatSukcesu = ref('');

watch(
  () => props.open,
  (isOpen) => {
    if (isOpen) {
      nazwaOrganizacji.value = '';
      login.value = '';
      email.value = '';
      haslo.value = '';
      powtorzHaslo.value = '';
      blad.value = '';
      wyslane.value = false;
      ladowanie.value = false;
      komunikatSukcesu.value = '';
    }
  },
);

async function wyslij() {
  blad.value = '';

  if (
    !nazwaOrganizacji.value.trim() ||
    !login.value.trim() ||
    !email.value.trim() ||
    !haslo.value
  ) {
    blad.value = 'Uzupełnij wszystkie wymagane pola.';
    return;
  }

  if (haslo.value !== powtorzHaslo.value) {
    blad.value = 'Hasła muszą być takie same.';
    return;
  }

  ladowanie.value = true;
  try {
    const utworzone = await api.register({
      nazwaOrganizacji: nazwaOrganizacji.value.trim(),
      login: login.value.trim(),
      email: email.value.trim(),
      haslo: haslo.value,
    });
    komunikatSukcesu.value = utworzone.message;
    wyslane.value = true;
  } catch (err) {
    blad.value =
      err instanceof ApiError
        ? err.message
        : 'Nie udało się utworzyć konta. Spróbuj ponownie.';
  } finally {
    ladowanie.value = false;
  }
}
</script>

<template>
  <div v-if="open" class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>Formularz utworzenia konta</h3>

      <div v-if="wyslane">
        <div class="preview-box ok">
          {{ komunikatSukcesu }}
        </div>
        <div class="modal-footer">
          <button type="button" @click="emit('close')">Zamknij</button>
        </div>
      </div>

      <template v-else>
        <p class="muted">
          Wypełnij poniższe dane, aby utworzyć konto organizacji w systemie Bank Żywności.
        </p>
        <form class="form-grid" style="max-width: none" @submit.prevent="wyslij">
          <div>
            <label>Nazwa organizacji</label>
            <input
              v-model.trim="nazwaOrganizacji"
              placeholder="np. Fundacja Pomocy"
              required
            />
          </div>
          <div>
            <label>Login</label>
            <input
              v-model.trim="login"
              minlength="3"
              placeholder="np. fundacja_pomocy"
              required
            />
          </div>
          <div>
            <label>Adres e-mail</label>
            <input
              v-model.trim="email"
              type="email"
              placeholder="np. kontakt@organizacja.pl"
              required
            />
          </div>
          <div>
            <label>Hasło</label>
            <input
              v-model="haslo"
              type="password"
              minlength="6"
              placeholder="Minimum 6 znaków"
              required
            />
          </div>
          <div>
            <label>Powtórz hasło</label>
            <input
              v-model="powtorzHaslo"
              type="password"
              minlength="6"
              placeholder="Powtórz hasło"
              required
            />
          </div>
          <p v-if="blad" class="error">{{ blad }}</p>
          <div class="modal-footer">
            <button type="button" class="btn-outline" :disabled="ladowanie" @click="emit('close')">
              Anuluj
            </button>
            <button type="submit" :disabled="ladowanie">
              {{ ladowanie ? 'Wysyłanie...' : 'Wyślij formularz' }}
            </button>
          </div>
        </form>
      </template>
    </div>
  </div>
</template>
