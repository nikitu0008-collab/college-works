#include "../include/bubbleSort.hpp"

#include <utility>

[[nodiscard]] auto bubble(std::vector<u32> &array) noexcept -> const void {
  const auto n = array.size();
  if (n < 2) {
    return;
  }

  for (size_t i = 0; i + 1 < n; i++) {
    bool swapped = false;
    for (size_t j = 0; j + 1 < n - i; j++) {
      if (array.at(j) > array.at(j + 1)) {
        std::swap(array.at(j), array.at(j + 1));
        swapped = true;
      }
    }
    if (!swapped) {
      break; // уже отсортировано
    }
  }
}
