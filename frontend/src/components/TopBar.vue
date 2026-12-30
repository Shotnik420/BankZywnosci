<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue';
import type { UserInfoDto } from '@/types/api';

const props = defineProps<{
  user: UserInfoDto;
}>();

const emit = defineEmits<{
  refresh: [];
  logout: [];
}>();

interface ProduktAlert {
  produktId: string;
  nazwa: string;
  iloscNaStanie: number;
  dataWaznosci: string;
  dniDoKonca: number;
  czyPrzeterminowany: boolean;
}

interface Powiadomienie {
  id: string;
  zapotrzebowanieId?: string;
  typ: string;
  tresc: string;
  przeczytane: boolean;
  dataUtworzenia: string;
}

interface MagazynierOption {
  login: string;
  nazwaOrganizacji?: string;
  nazwa?: string;
  imieNazwisko?: string;
}

const isOpen = ref(false);
const alerty = ref<ProduktAlert[]>([]);
const powiadomienia = ref<Powiadomienie[]>([]);
const magazynierzy = ref<MagazynierOption[]>([]);

const aktywnyAlertId = ref<string | null>(null);
const magazynierLogin = ref('');
const komunikatUtylizacji = ref('');

const liczbaPowiadomien = computed(() => {
  if (props.user.rola === 'Koordynator') return alerty.value.length;
  if (props.user.rola === 'Magazynier') {
    return powiadomienia.value.filter(p => !p.przeczytane).length || powiadomienia.value.length;
  }
  return 0;
});

const pobierzAlerty = async () => {
  if (props.user.rola !== 'Koordynator') return;
  try {
    const res = await fetch('/api/powiadomienia/alerty-waznosci', {
      credentials: 'include'
    });
    if (res.ok) {
      alerty.value = await res.json();
    }
  } catch (err) {
    console.error('Błąd pobierania alertów:', err);
  }
};

const pobierzPowiadomienia = async () => {
  if (props.user.rola !== 'Magazynier') return;
  try {
    const res = await fetch('/api/powiadomienia', {
      credentials: 'include'
    });
    if (res.ok) {
      powiadomienia.value = await res.json();
    }
  } catch (err) {
    console.error('Błąd pobierania powiadomień:', err);
  }
};

const pobierzMagazynierow = async () => {
  if (props.user.rola !== 'Koordynator') return;
  try {
    const res = await fetch('/api/uzytkownicy/magazynierzy', {
      credentials: 'include'
    });
    if (res.ok) {
      magazynierzy.value = await res.json();
    }
  } catch (err) {
    console.error('Błąd pobierania magazynierów:', err);
  }
};

const zaladujDane = () => {
  if (props.user.rola === 'Koordynator') {
    pobierzAlerty();
    pobierzMagazynierow();
  } else if (props.user.rola === 'Magazynier') {
    pobierzPowiadomienia();
  }
};

const handleRefresh = () => {
  emit('refresh');
  zaladujDane();
};

const toggleMenu = () => {
  isOpen.value = !isOpen.value;
  if (!isOpen.value) {
    aktywnyAlertId.value = null;
    komunikatUtylizacji.value = '';
  }
};

const otworzPrzypisanie = (produktId: string) => {
  aktywnyAlertId.value = aktywnyAlertId.value === produktId ? null : produktId;
  magazynierLogin.value = '';
  komunikatUtylizacji.value = '';
};

const wyslijUtylizacje = async (alert: ProduktAlert) => {
  if (!magazynierLogin.value) return;
  try {
    const res = await fetch('/api/powiadomienia/przypisz-utylizacje', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      credentials: 'include',
      body: JSON.stringify({
        produktId: alert.produktId,
        nazwaProduktu: alert.nazwa,
        iloscNaStanie: alert.iloscNaStanie,
        magazynierLogin: magazynierLogin.value
      })
    });

    if (res.ok) {
      komunikatUtylizacji.value = `Przypisano utylizację do: ${magazynierLogin.value}`;
      aktywnyAlertId.value = null;
      magazynierLogin.value = '';
    } else {
      komunikatUtylizacji.value = 'Nie udało się przypisać utylizacji.';
    }
  } catch (err) {
    console.error('Błąd przypisywania utylizacji:', err);
    komunikatUtylizacji.value = 'Błąd połączenia z serwerem.';
  }
};

onMounted(() => {
  zaladujDane();
});

watch(() => props.user.rola, () => {
  zaladujDane();
});
</script>

<template>
  <div class="card topbar">
    <div>
      <strong>{{ user.nazwaOrganizacji }}</strong>
      <span class="badge role-badge" style="margin-left: 8px">Rola: {{ user.rola }}</span>
      <span class="muted" style="margin-left: 8px">({{ user.login }})</span>
    </div>

    <div class="topbar-actions" style="display: flex; align-items: center; gap: 8px;">
      <!-- Ikonka dzwonka dla Koordynatora i Magazyniera -->
      <div v-if="user.rola === 'Koordynator' || user.rola === 'Magazynier'" class="alert-wrapper">
        <button
          type="button"
          class="btn-outline btn-sm alert-btn"
          @click="toggleMenu"
          :title="user.rola === 'Koordynator' ? 'Alerty daty ważności' : 'Powiadomienia i zlecenia'"
        >
          🔔
          <span v-if="liczbaPowiadomien > 0" class="alert-badge">
            {{ liczbaPowiadomien }}
          </span>
        </button>

        <div v-if="isOpen" class="alert-dropdown">
          <!-- Widok Koordynatora -->
          <template v-if="user.rola === 'Koordynator'">
            <div class="alert-header">
              <strong>Alerty ważności produktów</strong>
            </div>

            <div v-if="komunikatUtylizacji" class="alert-status">
              {{ komunikatUtylizacji }}
            </div>

            <div v-if="alerty.length === 0" class="alert-empty">
              Brak produktów z krótkim terminem ważności.
            </div>

            <ul v-else class="alert-list">
              <li
                v-for="alert in alerty"
                :key="alert.produktId"
                :class="['alert-item', { expired: alert.czyPrzeterminowany }]"
              >
                <div class="alert-title">
                  {{ alert.nazwa }} ({{ alert.iloscNaStanie }} szt.)
                </div>
                <div class="alert-meta">
                  <span v-if="alert.czyPrzeterminowany">
                    Przeterminowany! ({{ new Date(alert.dataWaznosci).toLocaleDateString('pl-PL') }})
                  </span>
                  <span v-else-if="alert.dniDoKonca === 0">
                    Ważny tylko do dzisiaj!
                  </span>
                  <span v-else>
                    Wygasa za {{ alert.dniDoKonca }} dni ({{ new Date(alert.dataWaznosci).toLocaleDateString('pl-PL') }})
                  </span>
                </div>

                <!-- Przypisanie utylizacji tylko dla produktów PO terminie -->
                <div v-if="alert.czyPrzeterminowany" class="utylizacja-section">
                  <button
                    type="button"
                    class="btn-outline btn-sm utylizacja-btn"
                    @click="otworzPrzypisanie(alert.produktId)"
                  >
                    Przypisz utylizację
                  </button>

                  <div v-if="aktywnyAlertId === alert.produktId" class="utylizacja-form">
                    <select v-model="magazynierLogin" class="utylizacja-input">
                      <option disabled value="">Wybierz magazyniera...</option>
                      <option v-for="m in magazynierzy" :key="m.login" :value="m.login">
                          {{ m.nazwaOrganizacji || m.nazwa || m.imieNazwisko }} ({{ m.login }})
                      </option>
                    </select>
                    <button
                      type="button"
                      class="secondary btn-sm utylizacja-submit"
                      :disabled="!magazynierLogin"
                      @click="wyslijUtylizacje(alert)"
                    >
                      Wyślij
                    </button>
                  </div>
                </div>
              </li>
            </ul>
          </template>

          <!-- Widok Magazyniera -->
          <template v-else-if="user.rola === 'Magazynier'">
            <div class="alert-header">
              <strong>Powiadomienia i zlecenia</strong>
            </div>

            <div v-if="powiadomienia.length === 0" class="alert-empty">
              Brak nowych powiadomień.
            </div>

            <ul v-else class="alert-list">
              <li
                v-for="p in powiadomienia"
                :key="p.id"
                :class="['alert-item', { expired: p.typ === 'Utylizacja' }]"
              >
                <div class="alert-title">{{ p.typ }}</div>
                <div class="alert-meta">{{ p.tresc }}</div>
                <div class="alert-date">
                  {{ new Date(p.dataUtworzenia).toLocaleString('pl-PL') }}
                </div>
              </li>
            </ul>
          </template>
        </div>
      </div>

      <button type="button" class="btn-outline btn-sm" @click="handleRefresh">Odśwież</button>
      <button type="button" class="secondary btn-sm" @click="emit('logout')">Wyloguj</button>
    </div>
  </div>
</template>

<style scoped>
.alert-wrapper {
  position: relative;
  display: inline-flex;
  align-items: center;
}

.alert-btn {
  position: relative;
  padding: 4px 10px;
  font-size: 1rem;
  line-height: 1;
}

.alert-badge {
  position: absolute;
  top: -6px;
  right: -6px;
  background-color: #e53935;
  color: #ffffff;
  font-size: 0.7rem;
  font-weight: bold;
  border-radius: 50%;
  padding: 2px 5px;
  min-width: 17px;
  text-align: center;
}

.alert-dropdown {
  position: absolute;
  right: 0;
  top: calc(100% + 8px);
  width: 340px;
  background: #ffffff;
  color: #222222;
  border: 1px solid #dddddd;
  border-radius: 8px;
  box-shadow: 0 4px 14px rgba(0, 0, 0, 0.16);
  z-index: 1000;
  overflow: hidden;
  text-align: left;
}

.alert-header {
  padding: 10px 14px;
  background-color: #f5f5f5;
  border-bottom: 1px solid #dddddd;
  font-size: 0.9rem;
}

.alert-status {
  padding: 8px 14px;
  background-color: #e8f5e9;
  color: #2e7d32;
  border-bottom: 1px solid #c8e6c9;
  font-size: 0.8rem;
  font-weight: 500;
}

.alert-empty {
  padding: 16px;
  text-align: center;
  color: #666666;
  font-size: 0.85rem;
}

.alert-list {
  list-style: none;
  margin: 0;
  padding: 0;
  max-height: 320px;
  overflow-y: auto;
}

.alert-item {
  padding: 10px 14px;
  border-bottom: 1px solid #eeeeee;
  font-size: 0.85rem;
}

.alert-item:last-child {
  border-bottom: none;
}

.alert-item.expired {
  background-color: #ffebee;
  border-left: 4px solid #e53935;
}

.alert-title {
  font-weight: 600;
  margin-bottom: 2px;
}

.alert-meta {
  font-size: 0.78rem;
  color: #555555;
}

.alert-date {
  font-size: 0.7rem;
  color: #888888;
  margin-top: 4px;
}

.utylizacja-section {
  margin-top: 6px;
}

.utylizacja-btn {
  font-size: 0.75rem;
  padding: 2px 8px;
  border-color: #e53935;
  color: #e53935;
}

.utylizacja-form {
  margin-top: 6px;
  display: flex;
  gap: 4px;
}

.utylizacja-input {
  flex: 1;
  padding: 4px 6px;
  font-size: 0.75rem;
  border: 1px solid #cccccc;
  border-radius: 4px;
  background-color: #ffffff;
}

.utylizacja-submit {
  font-size: 0.75rem;
  padding: 4px 8px;
}
</style>