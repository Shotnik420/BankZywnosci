<script setup lang="ts">
import { ref } from 'vue';
import { ApiError } from '@/api/client';
import { pobierzRaportPrzeplywuCsv, type TypOperacjiRaportu } from '@/api/raporty';
import type { KategoriaDto } from '@/types/api';

defineProps<{
  kategorie: KategoriaDto[];
}>();

function formatujDateLokalnaIso(date: Date): string {
  const rok = date.getFullYear();
  const miesiac = String(date.getMonth() + 1).padStart(2, '0');
  const dzien = String(date.getDate()).padStart(2, '0');
  return `${rok}-${miesiac}-${dzien}`;
}

const dzis = new Date();
const trzydziesciDniTemu = new Date(dzis.getFullYear(), dzis.getMonth(), dzis.getDate() - 30);

const dataOd = ref(formatujDateLokalnaIso(trzydziesciDniTemu));
const dataDo = ref(formatujDateLokalnaIso(dzis));
const kategoria = ref('');
const typOperacji = ref<TypOperacjiRaportu>('Wszystkie');

const ladowanie = ref(false);
const blad = ref('');

async function generujIPobierz() {
  blad.value = '';

  if (!dataOd.value || !dataDo.value) {
    blad.value = 'Wybierz zakres dat (od i do).';
    return;
  }

  if (dataOd.value > dataDo.value) {
    blad.value = 'Data początkowa (od) nie może być późniejsza niż data końcowa (do).';
    return;
  }

  ladowanie.value = true;
  try {
    const { blob, nazwaPliku } = await pobierzRaportPrzeplywuCsv({
      od: dataOd.value,
      do: dataDo.value,
      kategoria: kategoria.value,
      typOperacji: typOperacji.value,
    });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = nazwaPliku;
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
  } catch (err) {
    if (err instanceof ApiError) {
      blad.value = err.message;
    } else if (err instanceof Error) {
      blad.value = err.message;
    } else {
      blad.value = 'Nie udało się pobrać raportu CSV.';
    }
  } finally {
    ladowanie.value = false;
  }
}
</script>

<template>
  <div class="card">
    <h2>Raport przepływu towarów (.csv)</h2>
    <p class="muted" style="margin-top: -6px; margin-bottom: 14px">
      Eksport ilościowego przepływu magazynowego (przyjęcia darów oraz wydania z zaakceptowanych zapotrzebowań).
    </p>

    <form class="two-col" style="max-width: 760px" @submit.prevent="generujIPobierz">
      <div class="form-grid" style="max-width: none">
        <div>
          <label for="raport-od">Data od</label>
          <input id="raport-od" v-model="dataOd" type="date" required @input="blad = ''" />
        </div>

        <div>
          <label for="raport-do">Data do</label>
          <input id="raport-do" v-model="dataDo" type="date" required @input="blad = ''" />
        </div>
      </div>

      <div class="form-grid" style="max-width: none">
        <div>
          <label for="raport-kategoria">Kategoria (opcjonalnie)</label>
          <select id="raport-kategoria" v-model="kategoria">
            <option value="">Wszystkie kategorie</option>
            <option v-for="k in kategorie" :key="k.id" :value="k.nazwa">
              {{ k.nazwa }}
            </option>
          </select>
        </div>

        <div>
          <label for="raport-typ">Typ operacji</label>
          <select id="raport-typ" v-model="typOperacji">
            <option value="Wszystkie">Wszystkie</option>
            <option value="Przyjęcie">Przyjęcie</option>
            <option value="Wydanie">Wydanie</option>
          </select>
        </div>

        <div>
          <button type="submit" :disabled="ladowanie">
            {{ ladowanie ? 'Generowanie raportu...' : 'Generuj i pobierz raport (.csv)' }}
          </button>
        </div>
      </div>
    </form>

    <p v-if="blad" class="error" style="margin-top: 12px">{{ blad }}</p>
  </div>
</template>

