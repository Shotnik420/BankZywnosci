<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import type { KategoriaDto, NoweZapotrzebowanieDto, WynikDoboruDto } from '@/types/api';
import { formatujDateKrotka } from '@/utils/formatters';

const props = defineProps<{
  kategorie: KategoriaDto[];
  podgladDoboru: WynikDoboruDto | null;
}>();

const emit = defineEmits<{
  preview: [payload: NoweZapotrzebowanieDto];
  submit: [payload: NoweZapotrzebowanieDto];
}>();

const kategoria = ref('');
const ilosc = ref(25);

watch(
  () => props.kategorie,
  (list) => {
    if (list.length > 0 && !kategoria.value) {
      kategoria.value = list[0].nazwa;
      triggerPreview();
    }
  },
  { immediate: true },
);

const wybranaKategoriaOpis = computed(() => {
  const k = props.kategorie.find((x) => x.nazwa === kategoria.value);
  return k ? k.opis : '';
});

function triggerPreview() {
  if (!kategoria.value || !ilosc.value || ilosc.value < 1) return;
  emit('preview', { kategoria: kategoria.value, ilosc: ilosc.value });
}

function submit() {
  if (!kategoria.value || ilosc.value < 1) return;
  emit('submit', { kategoria: kategoria.value, ilosc: ilosc.value });
}
</script>

<template>
  <div class="card">
    <h2>Złóż nowe zapotrzebowanie na kategorię</h2>
    <div class="two-col">
      <form class="form-grid" style="max-width: none" @submit.prevent="submit">
        <div>
          <label>Kategoria asortymentu</label>
          <select v-model="kategoria" required @change="triggerPreview">
            <option v-for="k in kategorie" :key="k.id" :value="k.nazwa">
              {{ k.nazwa }} (dostępne na stanie: {{ k.dostepnaIlosc }} szt.)
            </option>
          </select>
          <p v-if="wybranaKategoriaOpis" class="muted" style="margin: 4px 0 0">
            {{ wybranaKategoriaOpis }}
          </p>
        </div>

        <div>
          <label>Potrzebna łączna ilość (szt.)</label>
          <input
            v-model.number="ilosc"
            type="number"
            min="1"
            required
            @input="triggerPreview"
          />
        </div>

        <div class="actions-row">
          <button type="submit">Wyślij zapotrzebowanie</button>
          <button type="button" class="btn-outline" @click="triggerPreview">
            Przelicz dobór (FEFO)
          </button>
        </div>
      </form>

      <div
        v-if="podgladDoboru"
        :class="['preview-box', podgladDoboru.pelnePokrycie ? 'ok' : 'warn']"
      >
        <h3 style="margin-bottom: 6px">Propozycja algorytmu doboru (FEFO)</h3>
        <p style="margin: 0 0 8px; font-size: 0.88rem">
          {{ podgladDoboru.podsumowanie }}
        </p>
        <ul v-if="podgladDoboru.dobraneProdukty.length" class="item-list">
          <li v-for="item in podgladDoboru.dobraneProdukty" :key="item.produktId">
            <strong>{{ item.nazwaProduktu }}</strong> — {{ item.ilosc }} szt.
            <span class="muted">
              ({{
                item.dataWaznosci
                  ? 'ważne do: ' + formatujDateKrotka(item.dataWaznosci)
                  : 'bez daty ważności'
              }})
            </span>
          </li>
        </ul>
        <p v-else class="muted" style="margin: 0">
          Brak produktów do dobrania w tej kategorii.
        </p>
      </div>
    </div>
  </div>
</template>
