function excange(banknote, coin) {
    coin = coin.sort((a, b) => b - a);
    let razmen = [];
    for (let i = 0; i < coin.length; i++) {
        while (coin[i] <= banknote) {
            razmen.push(coin[i]);
            banknote -= coin[i];
            if (banknote == 0) {
                return `Completed: ${razmen}`;
            }
        }
    }
    return `Exchange failed`;
}

let banknote = 1000;
let coin = [1, 500, 100, 500, 200];

console.log(excange(banknote, coin));