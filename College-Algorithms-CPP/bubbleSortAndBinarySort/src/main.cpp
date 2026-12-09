#include <cstdint>
#include <cstdlib>
#include <iostream>
#include <print>
#include <vector>

#include "../include/binarySort.hpp"
#include "../include/bubbleSort.hpp"

using u32 = uint32_t;
using u16 = uint16_t;

auto main() -> int {
  std::vector<u32> array = {20, 30, 52, 32, 42, 11, 11, 1, 4, 2, 2};

  auto printArray = [](const std::vector<u32> &arr) {
    for (const auto value : arr) {
      std::print("{} ", value);
    }
    std::println();
  };

  u16 answer = 0;
  while (answer != 3) {
    std::println("1. Bubble sort"
                 "2. Binary sort"
                 "3. Exit");

    if (!(std::cin >> answer)) {
      std::cin.clear();
      std::cin.ignore(1024, '\n');
      std::cerr << "Error: invalid input" << '\n';
      continue;
    }

    switch (answer) {
    case 1:
      bubble(array);
      printArray(array);
      break;
    case 2:
      binary(array);
      printArray(array);
      break;
    case 3:
      std::println("Exit...");
      break;
    default:
      std::cerr << "Error: invalid choice" << '\n';
      break;
    }
  }
  return EXIT_SUCCESS;
}
