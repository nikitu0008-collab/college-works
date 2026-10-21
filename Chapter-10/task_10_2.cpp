#include <print>
class Old {
    public:
    virtual constexpr auto print() const noexcept -> void { std::println("Old"); }
    //Виртуальный деструктор: без него delete по указателю на базовый класс
    //не вызывает деструктор наследника — undefined behavior
    virtual ~Old() = default;
    private:
};

class Nouveau : public Old {
public:
    constexpr auto print() const noexcept -> void {
        std::println("Nouveau");
    }
};

auto main() -> int {
    const Old oldObj;
    Nouveau const nouveauObj;

    oldObj.print();
    nouveauObj.print();

    const Old* arrOld = new Old();

    arrOld->print();
    delete arrOld;

    Old* arrNouveau = new Nouveau();

    arrNouveau->print();

    delete arrNouveau;

    return 0;
}
