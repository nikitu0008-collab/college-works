function sumAll(arr, i = 0) {
  if (i >= arr.length) return 0;
  return arr[i] + sumAll(arr, i + 1);
}

console.log(sumAll([1, 2, 3])); // 6   