#include "UdpSocket.hpp"

#include <cstring>
#include <iostream>
#include <print>

UdpSocket::~UdpSocket() {
    close();
}

auto UdpSocket::open() -> bool {
    close();
    socket_ = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (socket_ == kInvalidSocket) {
        std::println(stderr, "[UDP] socket() failed");
        return false;
    }

    // Allow quick restart / multiple instances on same machine (best effort).
    int yes = 1;
#ifdef _WIN32
    setsockopt(socket_, SOL_SOCKET, SO_REUSEADDR, reinterpret_cast<const char*>(&yes), sizeof(yes));
#else
    setsockopt(socket_, SOL_SOCKET, SO_REUSEADDR, &yes, sizeof(yes));
#ifdef SO_REUSEPORT
    setsockopt(socket_, SOL_SOCKET, SO_REUSEPORT, &yes, sizeof(yes));
#endif
#endif
    return true;
}

auto UdpSocket::bindPort(uint16_t port) -> bool {
    if (!isOpen() && !open()) {
        return false;
    }

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(port);
    addr.sin_addr.s_addr = htonl(INADDR_ANY);

    if (::bind(socket_, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) != 0) {
        std::println(stderr, "[UDP] bind() failed on port {}", port);
        return false;
    }
    return true;
}

auto UdpSocket::enableBroadcast(bool enabled) -> bool {
    if (!isOpen()) {
        return false;
    }
    int value = enabled ? 1 : 0;
#ifdef _WIN32
    // TODO сделать что то с этим
    const char* opt = reinterpret_cast<const char*>(&value);
#else
    const void* opt = &value;
#endif
    if (setsockopt(socket_, SOL_SOCKET, SO_BROADCAST, opt, sizeof(value)) != 0) {
        std::println(stderr, "[UDP] setsockopt(SO_BROADCAST) failed)");
        return false;
    }
    return true;
}

auto UdpSocket::setRecvTimeoutMs(int milliseconds) -> bool {
    if (!isOpen()) {
        return false;
    }
#ifdef _WIN32
    DWORD timeout = static_cast<DWORD>(milliseconds);
    return setsockopt(socket_, SOL_SOCKET, SO_RCVTIMEO, reinterpret_cast<const char*>(&timeout), sizeof(timeout)) == 0;
#else
    timeval tv{};
    tv.tv_sec = milliseconds / 1000;
    tv.tv_usec = (milliseconds % 1000) * 1000;
    return setsockopt(socket_, SOL_SOCKET, SO_RCVTIMEO, &tv, sizeof(tv)) == 0;
#endif
}

auto UdpSocket::sendTo(const std::string& ip, uint16_t port, const std::string& data) const -> bool {
    if (!isOpen()) {
        return false;
    }

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(port);
    if (inet_pton(AF_INET, ip.c_str(), &addr.sin_addr) != 1) {
        std::println(stderr, "[UDP] inet_pton failed for ip {}", ip);
        return false;
    }

    const int sent = ::sendto(socket_, data.data(), static_cast<int>(data.size()), 0,
                              reinterpret_cast<const sockaddr*>(&addr), sizeof(addr));
    return sent == static_cast<int>(data.size());
}

int UdpSocket::recvFrom(std::string& outData, std::string& senderIp, uint16_t& senderPort) const {
    outData.clear();
    senderIp.clear();
    senderPort = 0;
    if (!isOpen()) {
        return -1;
    }

    // TODO убрать
    char buffer[4096];
    sockaddr_in from{};
#ifdef _WIN32
    int fromLen = sizeof(from);
#else
    socklen_t fromLen = sizeof(from);
#endif
    const int received = ::recvfrom(socket_, buffer, static_cast<int>(sizeof(buffer) - 1), 0,
                                    reinterpret_cast<sockaddr*>(&from), &fromLen);
    if (received <= 0) {
        return received; // 0 or -1 (timeout/error)
    }

    // TODO
    buffer[received] = '\0';
    outData.assign(buffer, static_cast<size_t>(received));

    char ipBuf[INET_ADDRSTRLEN] = {};
    if (inet_ntop(AF_INET, &from.sin_addr, ipBuf, sizeof(ipBuf)) != nullptr) {
        senderIp = ipBuf;
    }
    senderPort = ntohs(from.sin_port);
    return received;
}

auto UdpSocket::close() -> void {
    closeSocket(socket_);
}

auto UdpSocket::isOpen() const -> bool {
    return socket_ != kInvalidSocket;
}
