function bis(arr, value) {
    let left = 0;
    let right = arr.length - 1;
    while (left <= right) {
        let middle = Math.floor((left + right) / 2);
        if (value === arr[middle]) { return middle; } else if (value < arr[middle]) {
            right = middle - 1;
        } else {
            left = middle + 1;
        }
    }
    return -1;
}

const arr1 = [2, 3, 6, 24, 43, 45, 454, 456, 654];
console.log(bis(arr1, 10));
console.log(bis(arr1, 43));

function binarySearch(arr, value) {
    let left = 0;
    let right = arr.length - 1;
    while (left <= right) {
        let middle = Math.floor((left + right) / 2);
        if (arr[middle] === value) { return middle; } else if (arr[middle] > value) { right = middle - 1; } else { left = middle + 1; }
    }
    return -1;
}