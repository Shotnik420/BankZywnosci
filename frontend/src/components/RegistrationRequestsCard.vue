<script setup lang="ts">
import { computed, ref } from 'vue';
import type { StatusKontaValue, WniosekRejestracjiDto } from '@/types/api';
import { formatujDate } from '@/utils/formatters';

const props = defineProps<{
  wnioski: WniosekRejestracjiDto[];
}>();

const emit = defineEmits<{
  accept: [login: string];
  reject: [login: string, powod: string | null];
}>();

type FiltrStatusu = 'Wszystkie' | StatusKontaValue;

const aktywnyFiltr = ref<FiltrStatusu>('Wszystkie');
const wniosekDoOdrzucenia = ref<WniosekRejestracjiDto | null>(null);
const powodOdrzucenia = ref('');

const etykietyStatusu: Record<StatusKontaValue, string> = {
  Oczekujace: 'Oczekuje na akceptację',
  Aktywne: 'Zaakceptowane',
  Odrzucone: 'Odrzucone',
};

const liczbaOczekujacych = computed(
  () => props.wnioski.filter((w) => w.statusKonta === 'Oczekujace').length,
);

const przefiltrowane = computed(() => {
  if (aktywnyFiltr.value === 'Wszystkie') return props.wnioski;
  return props.wnioski.filter((w) => w.statusKonta === aktywnyFiltr.value);
});

function otworzOdrzucenie(wniosek: WniosekRejestracjiDto) {
  wniosekDoOdrzucenia.value = wniosek;
  powodOdrzucenia.value = '';
}

function zatwierdzOdrzucenie() {
  if (!wniosekDoOdrzucenia.value) return;
  emit('reject', wniosekDoOdrzucenia.value.login, powodOdrzucenia.value.trim() || null);
  wniosekDoOdrzucenia.value = null;
  powodOdrzucenia.value = '';
}
</script>

<template>
  <div class="card">
    <div class="topbar" style="margin-bottom: 10px">
      <h2 style="margin-bottom: 0">Wnioski o utworzenie konta organizacji</h2>
      <span v-if="liczbaOczekujacych > 0" class="badge account-Oczekujace">
        Oczekujących: {{ liczbaOczekujacych }}
      </span>
    </div>
    <p class="muted" style="margin-top: 0">
      Organizacja może się zalogować dopiero po zaakceptowaniu jej formularza rejestracyjnego.
    </p>

    <div class="filter-row">
      <button
        type="button"
        :class="['btn-sm', aktywnyFiltr === 'Wszystkie' ? '' : 'btn-outline']"
        @click="aktywnyFiltr = 'Wszystkie'"
      >
        Wszystkie ({{ wnioski.length }})
      </button>
      <button
        type="button"
        :class="['btn-sm', aktywnyFiltr === 'Oczekujace' ? '' : 'btn-outline']"
        @click="aktywnyFiltr = 'Oczekujace'"
      >
        Oczekujące ({{ liczbaOczekujacych }})
      </button>
      <button
        type="button"
        :class="['btn-sm', aktywnyFiltr === 'Aktywne' ? '' : 'btn-outline']"
        @click="aktywnyFiltr = 'Aktywne'"
      >
        Zaakceptowane
      </button>
      <button
        type="button"
        :class="['btn-sm', aktywnyFiltr === 'Odrzucone' ? '' : 'btn-outline']"
        @click="aktywnyFiltr = 'Odrzucone'"
      >
        Odrzucone
      </button>
    </div>

    <p v-if="przefiltrowane.length === 0" class="muted">
      Brak wniosków rejestracyjnych w wybranej kategorii.
    </p>

    <table v-else>
      <thead>
        <tr>
          <th>Data zgłoszenia</th>
          <th>Organizacja</th>
          <th>Login</th>
          <th>Adres e-mail</th>
          <th>Status</th>
          <th>Decyzja / uwagi</th>
          <th>Akcje</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="w in przefiltrowane" :key="w.login">
          <td class="mono">
            {{ w.dataRejestracji ? formatujDate(w.dataRejestracji) : 'Konto systemowe' }}
          </td>
          <td>
            <strong>{{ w.nazwaOrganizacji }}</strong>
          </td>
          <td class="mono">{{ w.login }}</td>
          <td>{{ w.email || '—' }}</td>
          <td>
            <span :class="['badge', 'account-' + w.statusKonta]">
              {{ etykietyStatusu[w.statusKonta] }}
            </span>
          </td>
          <td class="muted">
            <template v-if="w.decyzjaPrzez">
              <div>{{ w.decyzjaPrzez }} ({{ formatujDate(w.dataDecyzji) }})</div>
              <div v-if="w.powodOdrzucenia">Powód: {{ w.powodOdrzucenia }}</div>
            </template>
            <span v-else>—</span>
          </td>
          <td>
            <div class="actions-row">
              <button
                v-if="w.statusKonta === 'Oczekujace'"
                type="button"
                class="btn-sm"
                @click="emit('accept', w.login)"
              >
                Akceptuj
              </button>
              <button
                v-if="w.statusKonta === 'Oczekujace'"
                type="button"
                class="btn-sm btn-danger"
                @click="otworzOdrzucenie(w)"
              >
                Odrzuć
              </button>
              <button
                v-if="w.statusKonta === 'Odrzucone'"
                type="button"
                class="btn-sm btn-outline"
                @click="emit('accept', w.login)"
              >
                Akceptuj mimo to
              </button>
              <span v-if="w.statusKonta === 'Aktywne'" class="muted">Zatwierdzone</span>
            </div>
          </td>
        </tr>
      </tbody>
    </table>

    <!-- Modal podania powodu odrzucenia -->
    <div
      v-if="wniosekDoOdrzucenia"
      class="modal-backdrop"
      @click.self="wniosekDoOdrzucenia = null"
    >
      <div class="modal">
        <h3>Odrzucenie wniosku rejestracyjnego</h3>
        <p class="muted">
          Odrzucasz wniosek organizacji
          <strong>{{ wniosekDoOdrzucenia.nazwaOrganizacji }}</strong>
          (login: <strong>{{ wniosekDoOdrzucenia.login }}</strong>).
        </p>
        <form class="form-grid" style="max-width: none" @submit.prevent="zatwierdzOdrzucenie">
          <div>
            <label>Powód odrzucenia (opcjonalnie)</label>
            <textarea
              v-model="powodOdrzucenia"
              rows="3"
              placeholder="np. Brak potwierdzenia danych organizacji"
            />
          </div>
          <div class="modal-footer">
            <button
              type="button"
              class="btn-outline"
              @click="wniosekDoOdrzucenia = null"
            >
              Anuluj
            </button>
            <button type="submit" class="btn-danger">Odrzuć wniosek</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>
