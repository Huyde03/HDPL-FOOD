import { defineStore } from 'pinia';
import axios from 'axios';

export const useAdminStore = defineStore('admin', {
  state: () => ({
    stats: {
      totalFoodItems: 0,
      totalCombos: 0,
      totalOrders: 0,
      totalRevenue: 0
    }
  }),
  actions: {
    async fetchDashboardStats() {
      try {
        // Gá»i Ä‘áº¿n API Backend mÃ  Huy Ä‘Ã£ cháº¡y dotnet run
        const response = await axios.get('http://localhost:5266/api/Admin/Stats');
        this.stats = response.data;
      } catch (error) {
        console.error("Lá»—i láº¥y dá»¯ liá»‡u Admin:", error);
      }
    }
  }
});