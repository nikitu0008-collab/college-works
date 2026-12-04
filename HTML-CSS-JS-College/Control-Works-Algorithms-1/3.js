function bubbleSortDesc(arr) {
  for (let i = 0; i < arr.length - 1; i++) {
        for (let j = 0; j < arr.length - i - 1; j++) {
            if (arr[j] > arr[j + 1]) {
                let temp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = temp;
            }
        }
    }
    return arr;
}

console.log(bubbleSortDesc([7, 5, 4, 2, 3, 1, 8, 6])); // [8,7,6,5,4,3,2,1]   