<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { getTournaments } from '@/api/tournaments'
import TournamentCard from '@/components/tournaments/TournamentCard.vue'
import type { Tournament } from '@/types/tournament'
import heroImage from '@/assets/home.jpg'

const tournaments = ref<Tournament[]>([])
const isLoading = ref(true)
const error = ref('')

const controller = new AbortController()

function getToday(): string {
  const today = new Date()

  const year = today.getFullYear()
  const month = String(today.getMonth() + 1).padStart(2, '0')
  const day = String(today.getDate()).padStart(2, '0')

  return `${year}-${month}-${day}`
}

const upcomingTournaments = computed(() => {
  const today = getToday()

  return tournaments.value
    .filter(tournament =>
      tournament.endDate >= today &&
      tournament.status !== 'Draft'
    )
    .sort((a, b) =>
      a.startDate.localeCompare(b.startDate)
    )
    .slice(0, 2)
})

async function loadTournaments() {
  isLoading.value = true
  error.value = ''

  try {
    tournaments.value = await getTournaments(controller.signal)
  } catch (err) {
    if (!controller.signal.aborted) {
      error.value = 'Не удалось загрузить ближайшие турниры.'
      console.error(err)
    }
  } finally {
    if (!controller.signal.aborted) {
      isLoading.value = false
    }
  }
}

onMounted(() => {
  void loadTournaments()
})

onUnmounted(() => {
  controller.abort()
})
</script>


<template>
  <div class="home-page">
    <section class="home-hero"
             :style="{ '--hero-image': `url('${heroImage}')` }">
      <div class="home-hero__content">
        <h1>
          РобоРегламент
        </h1>

        <p>
          Платформа для организации и проведения соревнований по робототехнике.
        </p>

        <div class="home-hero__actions">
          <RouterLink to="/tournaments" class="btn btn-primary">
            Найти соревнование
          </RouterLink>

          <RouterLink to="/about" class="btn btn-outline">
            О платформе
          </RouterLink>
        </div>
      </div>
    </section>

    <section class="home-navigation">
      <h2>Разделы платформы</h2>

      <div class="navigation-grid">
        <RouterLink to="/tournaments" class="navigation-card">
          <h3>Турниры</h3>
          <p>Расписание и регистрация</p>
        </RouterLink>

        <RouterLink :to="{ name: 'coach-teams' }"
                    class="navigation-card">
          <h3>Тренерам</h3>
          <p>Управление составами команд и заявками на турниры</p>
        </RouterLink>

        <RouterLink :to="{ name: 'organizer-tournaments' }"
                    class="navigation-card">
          <h3>Организаторам</h3>
          <p>Управление турнирами</p>
        </RouterLink>
      </div>
    </section>

    <section class="home-tournaments">
      <div class="home-tournaments__header">
        <div>
          <h2>Ближайшие турниры</h2>
        </div>

        <RouterLink to="/tournaments" class="home-tournaments__link">
          Все турниры →
        </RouterLink>
      </div>

      <div v-if="isLoading" class="home-tournaments__message">
        Загружаем турниры...
      </div>

      <div v-else-if="error" class="home-tournaments__message" role="alert">
        {{ error }}
      </div>

      <div v-else-if="upcomingTournaments.length > 0"
           class="home-tournaments__grid">
        <TournamentCard v-for="tournament in upcomingTournaments"
                        :key="tournament.id"
                        :tournament="tournament" />
      </div>

      <div v-else class="home-tournaments__message">
        Пока нет предстоящих турниров.
      </div>
    </section>

  </div>
</template>
