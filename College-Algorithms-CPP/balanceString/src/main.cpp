#include <cstdlib>
#include <print>
#include <stack>
#include <string>

auto checkBalance(const std::string &str) -> bool {
    std::stack<char> st;
    for (size_t i = 0; i < str.size(); i++) {
        if (str.at(i) == '{') {
            st.push(str.at(i));
        } else if (str.at(i) == '}') {
            if (st.empty() || st.top() != '{')
                return false;
            st.pop();
        }
    }
    return st.empty();
}

auto main() -> int {
    std::string s = "{[()]}";
    std::println("Balance: {}", checkBalance(s));
    return EXIT_SUCCESS;
}
