
<script setup lang="ts">
import heroImage from "@/assets/about.jpg"
const steps = [
  {
    number: '01',
    title: 'Создать турнир',
    description: 'Организатор задаёт сроки и условия участия в турнире',
  },
  {
    number: '02',
    title: 'Заявить команду',
    description: 'Тренер регистрирует команду на турнир',
  },
  {
    number: '03',
    title: 'Проверить заявку',
    description: 'Организатор принимает решение о допуске команды к турниру',
  },
  {
    number: '04',
      title: 'Аккредитовать',
      description: 'Подтверждение состава команды',
  },
]
</script>

<template>
  <div class="about-page">
    <section class="about-intro">
      <h1>О платформе</h1>
    </section>

    <section class="about-hero"
             :style="{ '--hero-image': `url('${heroImage}')` }">
      <div class="about-hero__content">
        <h2>
          Соревнования<br />
          по понятным правилам
        </h2>

        <p>
          Система предназначена для регистрации команд, проведения жеребьёвки, судейства и публикации результатов соревнований.
        </p>
      </div>

    </section>

    <section class="about-workflow">
      <div class="about-workflow__heading">
        <h2>Как работает система</h2>
      </div>

      <div class="about-workflow__grid">
        <article v-for="step in steps"
                 :key="step.number"
                 class="about-step">
          <span class="about-step__number">
            {{ step.number }}
          </span>

          <h3>{{ step.title }}</h3>
          <p>{{ step.description }}</p>
        </article>
      </div>
    </section>
  </div>
</template>
