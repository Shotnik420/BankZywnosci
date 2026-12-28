<script setup lang="ts">
import type { UserInfoDto } from '@/types/api';

defineProps<{
  user: UserInfoDto;
}>();

const emit = defineEmits<{
  refresh: [];
  logout: [];
}>();
</script>

<template>
  <div class="card topbar">
    <div>
      <strong>{{ user.nazwaOrganizacji }}</strong>
      <span class="badge role-badge" style="margin-left: 8px">Rola: {{ user.rola }}</span>
      <span class="muted" style="margin-left: 8px">({{ user.login }})</span>
    </div>
    <div class="topbar-actions">
      <button type="button" class="btn-outline btn-sm" @click="emit('refresh')">Odśwież</button>
      <button type="button" class="secondary btn-sm" @click="emit('logout')">Wyloguj</button>
    </div>
  </div>
</template>
