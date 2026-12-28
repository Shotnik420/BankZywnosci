<script setup lang="ts">
import { ref, watch } from 'vue';
import type {
  AkceptacjaZapotrzebowaniaDto,
  MagazynierDto,
  ZapotrzebowanieDto,
} from '@/types/api';
import { formatujDateKrotka } from '@/utils/formatters';

const props = defineProps<{
  zapotrzebowanie: ZapotrzebowanieDto | null;
  magazynierzy: MagazynierDto[];
}>();

const emit = defineEmits<{
  close: [];
  confirm: [id: string, payload: AkceptacjaZapotrzebowaniaDto];
}>();

const magazynierLogin = ref('');
const komentarzKoordynatora = ref('');

watch(
  () => props.zapotrzebowanie,
  (item) => {
    if (item) {
      magazynierLogin.value = props.magazynierzy[0]?.login ?? '';
      komentarzKoordynatora.value = '';
    }
  },
);

function submit() {
  if (!props.zapotrzebowanie) return;
  emit('confirm', props.zapotrzebowanie.id, {
    magazynierLogin: magazynierLogin.value,
    komentarzKoordynatora: komentarzKoordynatora.value || null,
  });
}
</script>

<template>
  <div v-if="zapotrzebowanie" class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>Akceptacja zapotrzebowania</h3>
      <p class="muted">
        <strong>{{ zapotrzebowanie.odbiorca }}</strong> — kategoria
        <strong>{{ zapotrzebowanie.kategoria }}</strong> ({{ zapotrzebowanie.ilosc }} szt.).
        Akceptacja zarezerwuje dobrane produkty ze stanu magazynowego (FEFO).
      </p>

      <div
        v-if="zapotrzebowanie.dobraneProdukty?.length"
        class="preview-box ok"
        style="margin-bottom: 12px"
      >
        <strong style="font-size: 0.86rem">Dobrane pozycje do wydania:</strong>
        <ul class="item-list">
          <li v-for="p in zapotrzebowanie.dobraneProdukty" :key="p.produktId">
            {{ p.nazwaProduktu }} — <strong>{{ p.ilosc }} szt.</strong>
            <span v-if="p.dataWaznosci" class="muted">
              ({{ formatujDateKrotka(p.dataWaznosci) }})
            </span>
          </li>
        </ul>
      </div>

      <form class="form-grid" style="max-width: none" @submit.prevent="submit">
        <div>
          <label>Przypisz magazyniera (wymagane)</label>
          <select v-model="magazynierLogin" required>
            <option disabled value="">-- Wybierz magazyniera --</option>
            <option v-for="m in magazynierzy" :key="m.login" :value="m.login">
              {{ m.nazwa }} ({{ m.login }})
            </option>
          </select>
        </div>

        <div>
          <label>Komentarz (opcjonalnie)</label>
          <textarea
            v-model="komentarzKoordynatora"
            rows="2"
            placeholder="np. Proszę przygotować do piątku"
          />
        </div>

        <div class="modal-footer">
          <button type="button" class="btn-outline" @click="emit('close')">Anuluj</button>
          <button type="submit">Akceptuj, zarezerwuj stan i przypisz</button>
        </div>
      </form>
    </div>
  </div>
</template>
