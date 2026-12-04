let arr = [];
const count = +prompt("Enter count: ");

for (let i = 0; i < count; i++) {
    const value = +prompt(`Enter element ${i}: `)
    arr.push(value);
    console.log(`arr: ${arr[i]}`)
}