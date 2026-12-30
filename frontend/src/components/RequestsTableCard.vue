<script setup lang="ts">
import {
  STANY_TEKST,
  StanRealizacji,
  type RolaUzytkownika,
  type StanRealizacjiValue,
  type ZapotrzebowanieDto,
} from '@/types/api';
import { formatujDate, formatujDateKrotka } from '@/utils/formatters';

defineProps<{
  rola: RolaUzytkownika;
  zapotrzebowania: ZapotrzebowanieDto[];
}>();

const emit = defineEmits<{
  accept: [item: ZapotrzebowanieDto];
  edit: [item: ZapotrzebowanieDto];
  reject: [item: ZapotrzebowanieDto];
  cancel: [item: ZapotrzebowanieDto];
  changeStatus: [id: string, stan: StanRealizacjiValue];
}>();
</script>

<template>
  <div class="card">
    <h2 v-if="rola === 'Koordynator'">Obsługa zapotrzebowań (Panel Koordynatora)</h2>
    <h2 v-else-if="rola === 'Magazynier'">
      Zapotrzebowania przypisane do realizacji (Panel Magazyniera)
    </h2>
    <h2 v-else>Twoje zapotrzebowania</h2>

    <p v-if="zapotrzebowania.length === 0" class="muted">
      {{
        rola === 'Magazynier'
          ? 'Nie masz obecnie przypisanych zapotrzebowań.'
          : 'Brak zapotrzebowań do wyświetlenia.'
      }}
    </p>

    <table v-else>
      <thead>
        <tr>
          <th>Data</th>
          <th v-if="rola !== 'Organizacja'">Organizacja</th>
          <th>Kategoria i ilość</th>
          <th>Dobrane produkty (algorytm FEFO)</th>
          <th>Magazynier</th>
          <th>Status</th>
          <th>Uwagi</th>
          <th>Akcje</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="z in zapotrzebowania" :key="z.id">
          <td class="mono">{{ formatujDate(z.dataUtworzenia) }}</td>
          <td v-if="rola !== 'Organizacja'">
            <strong>{{ z.odbiorca }}</strong>
          </td>
          <td>
            <span class="badge cat-badge">{{ z.kategoria }}</span>
            <div style="margin-top: 4px">
              Żądane: <strong>{{ z.ilosc }} szt.</strong>
            </div>
            <div class="muted">Dobrane: {{ z.lacznieDobrano }}/{{ z.ilosc }} szt.</div>
          </td>
          <td>
            <ul
              v-if="z.dobraneProdukty && z.dobraneProdukty.length"
              class="item-list"
              style="margin-top: 0"
            >
              <li
                v-for="p in z.dobraneProdukty"
                :key="p.produktId + p.nazwaProduktu"
              >
                <strong>{{ p.nazwaProduktu }}</strong> × {{ p.ilosc }}
                <span v-if="p.dataWaznosci" class="muted">
                  ({{ formatujDateKrotka(p.dataWaznosci) }})
                </span>
              </li>
            </ul>
            <span v-else class="muted">{{ z.nazwaProduktu }}</span>
          </td>
          <td>
            <span v-if="z.przypisanyMagazynierNazwa">{{ z.przypisanyMagazynierNazwa }}</span>
            <span v-else class="muted">Nie przypisano</span>
          </td>
          <td>
            <span :class="['badge', 'status-' + z.stanRealizacji]">
              {{ STANY_TEKST[z.stanRealizacji] || 'Nieznany' }}
            </span>
          </td>
          <td class="muted">{{ z.komentarzKoordynatora || '—' }}</td>

          <!-- AKCJE KOORDYNATORA -->
          <td v-if="rola === 'Koordynator'">
            <div class="actions-row">
              <button
                v-if="z.stanRealizacji === StanRealizacji.Zlozone"
                type="button"
                class="btn-sm"
                @click="emit('accept', z)"
              >
                Akceptuj
              </button>
              <button
                v-if="z.stanRealizacji === StanRealizacji.Zlozone"
                type="button"
                class="btn-sm btn-info"
                @click="emit('edit', z)"
              >
                Edytuj
              </button>
              <button
                v-if="
                  z.stanRealizacji !== StanRealizacji.Odrzucone &&
                  z.stanRealizacji !== StanRealizacji.Zrealizowane
                "
                type="button"
                class="btn-sm btn-danger"
                @click="emit('reject', z)"
              >
                Odrzuć
              </button>
              <button
                v-if="z.stanRealizacji === StanRealizacji.Zaakceptowane"
                type="button"
                class="btn-sm btn-warn"
                @click="emit('changeStatus', z.id, StanRealizacji.DoOdbioru)"
              >
                Do odbioru
              </button>
              <button
                v-if="z.stanRealizacji === StanRealizacji.DoOdbioru"
                type="button"
                class="btn-sm secondary"
                @click="emit('changeStatus', z.id, StanRealizacji.Zrealizowane)"
              >
                Zrealizowane
              </button>
            </div>
          </td>

          <!-- AKCJE MAGAZYNIERA -->
          <td v-if="rola === 'Magazynier'">
            <div class="actions-row">
              <button
                v-if="z.stanRealizacji === StanRealizacji.Zaakceptowane"
                type="button"
                class="btn-sm"
                @click="emit('changeStatus', z.id, StanRealizacji.DoOdbioru)"
              >
                Gotowe do odbioru
              </button>
              <button
                v-if="z.stanRealizacji === StanRealizacji.DoOdbioru"
                type="button"
                class="btn-sm secondary"
                @click="emit('changeStatus', z.id, StanRealizacji.Zrealizowane)"
              >
                Oznacz jako zrealizowane
              </button>
              <span
                v-if="
                  z.stanRealizacji !== StanRealizacji.Zaakceptowane &&
                  z.stanRealizacji !== StanRealizacji.DoOdbioru
                "
                class="muted"
              >
                Zakończone
              </span>
            </div>
          </td>

          <!-- AKCJE ORGANIZACJI -->
          <td v-if="rola === 'Organizacja'">
            <div class="actions-row">
              <button
                v-if="z.stanRealizacji === StanRealizacji.Zlozone"
                type="button"
                class="btn-sm btn-danger"
                @click="emit('cancel', z)"
              >
                Anuluj
              </button>
              <span v-else class="muted">—</span>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>