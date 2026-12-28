<script setup lang="ts">
import { ref, watch } from 'vue';
import type {
  EdycjaZapotrzebowaniaDto,
  KategoriaDto,
  ZapotrzebowanieDto,
} from '@/types/api';

const props = defineProps<{
  zapotrzebowanie: ZapotrzebowanieDto | null;
  kategorie: KategoriaDto[];
}>();

const emit = defineEmits<{
  close: [];
  save: [id: string, payload: EdycjaZapotrzebowaniaDto];
}>();

const kategoria = ref('');
const ilosc = ref(1);
const komentarzKoordynatora = ref('');

watch(
  () => props.zapotrzebowanie,
  (item) => {
    if (item) {
      kategoria.value = item.kategoria || props.kategorie[0]?.nazwa || 'Jedzenie';
      ilosc.value = item.ilosc;
      komentarzKoordynatora.value = item.komentarzKoordynatora || '';
    }
  },
);

function submit() {
  if (!props.zapotrzebowanie) return;
  emit('save', props.zapotrzebowanie.id, {
    kategoria: kategoria.value,
    ilosc: ilosc.value,
    komentarzKoordynatora: komentarzKoordynatora.value || null,
  });
}
</script>

<template>
  <div v-if="zapotrzebowanie" class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>Edycja zapotrzebowania</h3>
      <p class="muted">
        Po zapisaniu algorytm FEFO ponownie dobierze produkty ze stanu, a
        <strong>{{ zapotrzebowanie.odbiorca }}</strong> otrzyma powiadomienie.
      </p>

      <form class="form-grid" style="max-width: none" @submit.prevent="submit">
        <div>
          <label>Kategoria</label>
          <select v-model="kategoria" required>
            <option v-for="k in kategorie" :key="k.id" :value="k.nazwa">
              {{ k.nazwa }} (dostępne: {{ k.dostepnaIlosc }} szt.)
            </option>
          </select>
        </div>

        <div>
          <label>Ilość (szt.)</label>
          <input v-model.number="ilosc" type="number" min="1" required />
        </div>

        <div>
          <label>Komentarz / powód edycji</label>
          <textarea
            v-model="komentarzKoordynatora"
            rows="2"
            placeholder="np. Skorygowano ilość według stanu magazynu"
          />
        </div>

        <div class="modal-footer">
          <button type="button" class="btn-outline" @click="emit('close')">Anuluj</button>
          <button type="submit" class="btn-info">Zapisz zmiany</button>
        </div>
      </form>
    </div>
  </div>
</template>
