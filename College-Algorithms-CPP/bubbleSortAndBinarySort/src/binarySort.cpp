#include "../include/binarySort.hpp"

// Бинарная сортировка (binary insertion sort):
// для каждого элемента бинарным поиском находим позицию вставки
// в уже отсортированном префиксе и сдвигаем хвост.
[[nodiscard]] auto binary(std::vector<u32> &array) noexcept -> const void {
  const auto n = array.size();
  if (n < 2) {
    return;
  }

  for (size_t i = 1; i < n; i++) {
    const u32 key = array.at(i);

    // upper_bound: ищем позицию после всех равных элементов
    // (чтобы сортировка оставалась стабильной)
    size_t left = 0, right = i;
    while (left < right) {
      const size_t mid = left + (right - left) / 2;
      if (array.at(mid) <= key) {
        left = mid + 1;
      } else {
        right = mid;
      }
    }

    // Сдвигаем элементы [left, i) вправо на 1
    for (size_t j = i; j > left; j--) {
      array.at(j) = array.at(j - 1);
    }
    array.at(left) = key;
  }
}
