<script setup lang="ts">
import CustomersView from './views/CustomersView.vue'
</script>

<template>
  <div id="app">
    <header class="app-header">
      <h1>BlazeDapper Vue</h1>
      <p>A modern Vue 3 frontend for BlazeDapper API</p>
    </header>
    <main class="app-main">
      <CustomersView />
    </main>
  </div>
</template>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, sans-serif;
  background-color: #f5f5f5;
  color: #333;
}

#app {
  min-height: 100vh;
}

.app-header {
  background: linear-gradient(135deg, #1976d2 0%, #1565c0 100%);
  color: white;
  padding: 30px 20px;
  text-align: center;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.app-header h1 {
  font-size: 32px;
  font-weight: 700;
  margin-bottom: 8px;
}

.app-header p {
  font-size: 16px;
  opacity: 0.9;
}

.app-main {
  padding: 20px;
}
</style>
