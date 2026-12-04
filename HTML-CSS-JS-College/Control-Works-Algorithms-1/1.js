function sumEven(arr, i = 0) {
  if (i >= arr.length) return 0;
  const current = arr[i] % 2 === 0 ? arr[i] : 0;
  return current + sumEven(arr, i + 1);
}

console.log(sumEven([1, 2, 3, 4, 5])); // 6   