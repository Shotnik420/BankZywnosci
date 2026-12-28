<script setup lang="ts">
import { ref, watch } from 'vue';

const props = defineProps<{
  open: boolean;
  initialLogin: string;
}>();

const emit = defineEmits<{
  close: [];
}>();

const loginLubEmail = ref('');
const wyslane = ref(false);

watch(
  () => props.open,
  (isOpen) => {
    if (isOpen) {
      loginLubEmail.value = props.initialLogin || '';
      wyslane.value = false;
    }
  },
);

function wyslij() {
  if (!loginLubEmail.value.trim()) return;
  wyslane.value = true;
}
</script>

<template>
  <div v-if="open" class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>Przypomnienie hasła</h3>

      <div v-if="wyslane">
        <div class="preview-box ok">
          Jeśli konto dla <strong>{{ loginLubEmail }}</strong> istnieje w systemie,
          instrukcja zresetowania hasła została wysłana na przypisany adres e-mail.
        </div>
        <div class="modal-footer">
          <button type="button" @click="emit('close')">Zamknij</button>
        </div>
      </div>

      <template v-else>
        <p class="muted">
          Podaj swój login lub adres e-mail. Wyślemy instrukcję umożliwiającą ustawienie nowego hasła.
        </p>
        <form class="form-grid" style="max-width: none" @submit.prevent="wyslij">
          <div>
            <label>Login lub adres e-mail</label>
            <input
              v-model.trim="loginLubEmail"
              placeholder="np. koordynator lub jan@bankzywnosci.pl"
              required
            />
          </div>
          <div class="modal-footer">
            <button type="button" class="btn-outline" @click="emit('close')">Anuluj</button>
            <button type="submit">Wyślij przypomnienie</button>
          </div>
        </form>
      </template>
    </div>
  </div>
</template>
