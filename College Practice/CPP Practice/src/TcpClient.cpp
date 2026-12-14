#include "TcpClient.hpp"

#include <print>
TcpClient::~TcpClient() {
    close();
}

auto TcpClient::connectTo(const std::string& ip, uint16_t port) -> bool {
    close();
    socket_ = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (socket_ == kInvalidSocket) {
        std::println(stderr, "[TCP] socket() failed");
        return false;
    }

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(port);
    if (inet_pton(AF_INET, ip.c_str(), &addr.sin_addr) != 1) {
        std::println(stderr, "[TCP] inet_pton failed for ip {}", ip);
        close();
        return false;
    }

    if (::connect(socket_, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) != 0) {
        std::println(stderr, "[TCP] connect() failed to {}:{}", ip, port);
        close();
        return false;
    }
    return true;
}

auto TcpClient::sendAll(const std::string& data) const -> bool {
    if (!isOpen()) {
        return false;
    }

    size_t total = 0;
    while (total < data.size()) {
        const int sent = ::send(socket_, data.data() + total, static_cast<int>(data.size() - total), 0);
        if (sent <= 0) {
            return false;
        }
        total += static_cast<size_t>(sent);
    }
    return true;
}

auto TcpClient::recvSome(std::string& out) const -> int {
    out.clear();
    if (!isOpen()) {
        return -1;
    }
    char buf[2048]; // TODO Исправить buf, сделать так, как делали на системном
    const int n = ::recv(socket_, buf, static_cast<int>(sizeof(buf) - 1), 0);
    if (n <= 0) {
        return n;
    }
    buf[n] = '\0';
    out.assign(buf, static_cast<size_t>(n));
    return n;
}

auto TcpClient::recvLine(std::string& line) const -> bool {
    line.clear();
    if (!isOpen()) {
        return false;
    }

    std::string buffer;
    char ch = 0; // TODO сделать что-то с этим
    while (true) {
        const int n = ::recv(socket_, &ch, 1, 0);
        if (n <= 0) {
            return false;
        }
        buffer.push_back(ch);
        if (ch == '\n') {
            break;
        }
        if (buffer.size() > 8192) {
            break; // safety limit
        }
    }
    line = buffer;
    return true;
}

auto TcpClient::close() -> void {
    closeSocket(socket_);
}

auto TcpClient::isOpen() const -> bool {
    return socket_ != kInvalidSocket;
}

auto TcpClient::sendLine(const std::string& ip, uint16_t port, const std::string& line) -> bool {
    TcpClient client;
    if (!client.connectTo(ip, port)) {
        return false;
    }
    return client.sendAll(line);
}
