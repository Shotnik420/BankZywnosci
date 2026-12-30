<script setup lang="ts">
import { ref, watch } from 'vue';
import { api, ApiError } from '@/api/client';

const props = defineProps<{
  open: boolean;
  initialLogin: string;
}>();

const emit = defineEmits<{
  close: [];
}>();

type ResetStep = 'request' | 'confirm' | 'done';

const step = ref<ResetStep>('request');
const loginLubEmail = ref('');
const komunikat = ref('');
const devResetToken = ref('');
const token = ref('');
const noweHaslo = ref('');
const powtorzNoweHaslo = ref('');
const blad = ref('');
const ladowanie = ref(false);

watch(
  () => props.open,
  (isOpen) => {
    if (isOpen) {
      step.value = 'request';
      loginLubEmail.value = props.initialLogin || '';
      komunikat.value = '';
      devResetToken.value = '';
      token.value = '';
      noweHaslo.value = '';
      powtorzNoweHaslo.value = '';
      blad.value = '';
      ladowanie.value = false;
    }
  },
);

async function wyslijProsbe() {
  blad.value = '';
  if (!loginLubEmail.value.trim()) {
    blad.value = 'Podaj login lub adres e-mail.';
    return;
  }

  ladowanie.value = true;
  try {
    const res = await api.requestPasswordReset({
      loginLubEmail: loginLubEmail.value.trim(),
    });
    komunikat.value = res.message;
    devResetToken.value = res.devResetToken ?? '';
    token.value = devResetToken.value;
    step.value = 'confirm';
  } catch (err) {
    blad.value =
      err instanceof ApiError
        ? err.message
        : 'Nie udało się wysłać prośby o zresetowanie hasła.';
  } finally {
    ladowanie.value = false;
  }
}

async function ustawNoweHaslo() {
  blad.value = '';
  if (!token.value.trim()) {
    blad.value = 'Podaj kod resetowania hasła.';
    return;
  }

  if (noweHaslo.value.length < 6) {
    blad.value = 'Nowe hasło musi mieć co najmniej 6 znaków.';
    return;
  }

  if (noweHaslo.value !== powtorzNoweHaslo.value) {
    blad.value = 'Hasła muszą być takie same.';
    return;
  }

  ladowanie.value = true;
  try {
    const res = await api.confirmPasswordReset({
      token: token.value.trim(),
      noweHaslo: noweHaslo.value,
    });
    komunikat.value = res.message;
    step.value = 'done';
  } catch (err) {
    blad.value =
      err instanceof ApiError
        ? err.message
        : 'Nie udało się zmienić hasła.';
  } finally {
    ladowanie.value = false;
  }
}
</script>

<template>
  <div v-if="open" class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>Przypomnienie hasła</h3>

      <div v-if="step === 'done'">
        <div class="preview-box ok">
          {{ komunikat }}
        </div>
        <div class="modal-footer">
          <button type="button" @click="emit('close')">Zamknij</button>
        </div>
      </div>

      <template v-else-if="step === 'confirm'">
        <div v-if="komunikat" class="preview-box ok" style="margin-bottom: 12px">
          {{ komunikat }}
        </div>

        <div v-if="devResetToken" class="preview-box warn" style="margin-bottom: 12px">
          <strong style="font-size: 0.85rem">Kod resetowania (tryb developerski):</strong>
          <div class="mono" style="margin-top: 4px; word-break: break-all">
            {{ devResetToken }}
          </div>
        </div>

        <form class="form-grid" style="max-width: none" @submit.prevent="ustawNoweHaslo">
          <div>
            <label>Kod resetowania hasła</label>
            <input
              v-model.trim="token"
              placeholder="Wklej kod resetowania"
              required
            />
          </div>
          <div>
            <label>Nowe hasło</label>
            <input
              v-model="noweHaslo"
              type="password"
              minlength="6"
              placeholder="Minimum 6 znaków"
              required
            />
          </div>
          <div>
            <label>Powtórz nowe hasło</label>
            <input
              v-model="powtorzNoweHaslo"
              type="password"
              minlength="6"
              placeholder="Powtórz nowe hasło"
              required
            />
          </div>
          <p v-if="blad" class="error">{{ blad }}</p>
          <div class="modal-footer">
            <button
              type="button"
              class="btn-outline"
              :disabled="ladowanie"
              @click="step = 'request'; blad = ''"
            >
              Wstecz
            </button>
            <button type="submit" :disabled="ladowanie">
              {{ ladowanie ? 'Zapisywanie...' : 'Zmień hasło' }}
            </button>
          </div>
        </form>
      </template>

      <template v-else>
        <p class="muted">
          Podaj swój login lub adres e-mail, aby wygenerować jednorazowy kod umożliwiający ustawienie nowego hasła.
        </p>
        <form class="form-grid" style="max-width: none" @submit.prevent="wyslijProsbe">
          <div>
            <label>Login lub adres e-mail</label>
            <input
              v-model.trim="loginLubEmail"
              placeholder="np. koordynator lub caritas@bankzywnosci.pl"
              required
            />
          </div>
          <p v-if="blad" class="error">{{ blad }}</p>
          <div class="modal-footer">
            <button
              type="button"
              class="btn-outline"
              :disabled="ladowanie"
              @click="step = 'confirm'; blad = ''"
            >
              Mam już kod
            </button>
            <button type="button" class="btn-outline" :disabled="ladowanie" @click="emit('close')">
              Anuluj
            </button>
            <button type="submit" :disabled="ladowanie">
              {{ ladowanie ? 'Wysyłanie...' : 'Wyślij kod' }}
            </button>
          </div>
        </form>
      </template>
    </div>
  </div>
</template>
