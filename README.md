# 🛒 Market Checkout Optimization (Queue vs. PQ)

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)

This project simulates a supermarket checkout counter to analyze customer processing times using different data structures. It compares a standard **First-In-First-Out (FIFO) Queue** with a **Priority Queue (PQ)** to demonstrate how scheduling affects efficiency.

## 📝 Problem Statement
A single checkout counter processes customers with varying item counts: `[7, 9, 5, 4, 15, 21, 6, 13, 3, 2]`. 
- **Scanning time:** 2.7 seconds per item.
- **Goal:** Calculate individual completion times and the overall average completion time for both Queue types.

## 🛠️ Data Structures Implemented

- **IntQueue (Standard Queue):** Implements FIFO logic. Customers are served in the exact order they arrive.
- **PQ (Priority Queue):** Implemented using a sorted `List<int>`. Customers with the fewest items are given priority, effectively implementing the **Shortest Job First (SJF)** scheduling policy.

## 📊 Comparison & Analysis

| Feature | Standard Queue (FIFO) | Priority Queue (SJF) |
| :--- | :--- | :--- |
| **Logic** | Arrival Order | Smallest Item Count First |
| **Average Time** | Higher | Significantly Lower |
| **Fairness** | Fair to all arrivals | Unfair to customers with many items |

### 🧠 The "8-Item Rule" Experiment (Hybrid Approach)
In Part C, we discuss a hybrid model: *What if customers with >8 items are moved to the back of the priority line?*

- **Advantages:** - Prevents "starvation" of customers with small baskets.
  - Maintains a very low average wait time for the majority of customers.
- **Disadvantages:** - Customers with large baskets may experience extreme delays (Total Starvation) if new "small-basket" customers keep arriving.
  - Potential for "LIFO-like" behavior for the heavy shoppers at the end of the line.

## 🚀 How to Run
1. Clone the repository.
2. Open the solution in Visual Studio.
3. Run the console application to see the side-by-side comparison of processing times and averages.
