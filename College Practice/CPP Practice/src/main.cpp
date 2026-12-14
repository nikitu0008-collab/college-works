#include "Common.hpp"
#include "TcpClient.hpp"
#include "TcpServer.hpp"
#include "UdpSocket.hpp"

#include <atomic>
#include <chrono>
#include <csignal>
#include <iostream>
#include <mutex>
#include <optional>
#include <print>
#include <string>
#include <thread>
#include <vector>

#ifdef _WIN32
#include <windows.h>
#else
#include <unistd.h>
#endif

namespace {

std::atomic<bool> gRunning{true};

auto signalHandler(int) -> void {
    gRunning.store(false);
}

auto printPeers(const std::vector<Peer>& peers, std::mutex& peersMutex) -> void {
    std::lock_guard<std::mutex> lock(peersMutex);
    if (peers.empty()) {
        std::println("No peers discovered yet");
        return;
    }
    std::println("Known peers:");
    for (const auto& p : peers) {
        // FIXME
        std::cout << " - " << p.nick << " | id=" << p.id << " | " << p.ip << ":" << p.port << "\n";
    }
}

auto upsertPeer(std::vector<Peer>& peers, std::mutex& peersMutex, const Peer& peer) -> void {
    std::lock_guard<std::mutex> lock(peersMutex);
    for (auto& p : peers) {
        if (p.id == peer.id) {
            p.nick = peer.nick;
            p.ip = peer.ip;
            p.port = peer.port;
            p.lastSeen = std::chrono::steady_clock::now();
            return;
        }
    }
    peers.push_back(peer);
}

auto removePeerById(std::vector<Peer>& peers, std::mutex& peersMutex, const std::string& id) -> void {
    std::lock_guard<std::mutex> lock(peersMutex);
    for (auto it = peers.begin(); it != peers.end(); ++it) {
        if (it->id == id) {
            peers.erase(it);
            return;
        }
    }
}

auto findPeerById(std::vector<Peer>& peers, std::mutex& peersMutex, const std::string& id) -> std::optional<Peer> {
    std::lock_guard<std::mutex> lock(peersMutex);
    for (const auto& p : peers) {
        if (p.id == id)
            return p;
    }
    return std::nullopt;
}

auto udpReceiveLoop(UdpSocket& udp, std::vector<Peer>& peers, std::mutex& peersMutex, const std::string& selfId,
                    std::atomic<bool>& running) -> void {
    while (running.load()) {
        std::string data;
        std::string senderIp;
        uint16_t senderPort = 0;
        const int n = udp.recvFrom(data, senderIp, senderPort);
        if (n <= 0) {
            continue; // timeout or transient error
        }

        ChatMessage msg;
        if (!parseMessage(data, msg)) {
            continue;
        }
        if (msg.senderId == selfId) {
            continue; // ignore our own broadcast
        }

        if (msg.type == "HELLO") {
            Peer p;
            p.id = msg.senderId;
            p.nick = msg.nick;
            p.ip = senderIp;
            p.port = kChatPort;
            p.lastSeen = std::chrono::steady_clock::now();
            upsertPeer(peers, peersMutex, p);
        } else if (msg.type == "BYE") {
            removePeerById(peers, peersMutex, msg.senderId);
            std::cout << "\n[INFO] Peer left: " << msg.nick << " (" << msg.senderId << ")\n> " << std::flush;
        }
    }
}

auto udpBeaconLoop(UdpSocket& udp, const std::string& selfId, const std::string& selfNick, std::atomic<bool>& running)
    -> void {
    const std::string hello = makeMessage("HELLO", selfId, selfNick, "");
    const std::string bye = makeMessage("BYE", selfId, selfNick, "");

    while (running.load()) {
        udp.sendTo("255.255.255.255", kChatPort, hello);
        for (size_t i = 0; i < 20 && running.load(); i++) {
            std::this_thread::sleep_for(std::chrono::milliseconds(100));
        }
    }

    // Best-effort BYE on exit.
    udp.sendTo("255.255.255.255", kChatPort, bye);
}

auto makeDefaultId() -> std::string {
    // Simple unique-ish id for local runs: PID + timestamp suffix.
    const auto now = std::chrono::system_clock::now().time_since_epoch();
    const auto ms = std::chrono::duration_cast<std::chrono::milliseconds>(now).count();
#ifdef _WIN32
    const unsigned long pid = static_cast<unsigned long>(::GetCurrentProcessId());
#else
    const unsigned long pid = static_cast<unsigned long>(::getpid());
#endif
    return "1205_" + std::to_string(pid) + "_" + std::to_string(ms % 10000);
}

} // namespace

auto main() -> int {
    std::signal(SIGINT, signalHandler);

    if (!netStartup()) {
        std::println(stderr, "Failed to initialize networking (WSAStartup)");
        return 1;
    }

    std::string nick;
    std::string selfId;

    std::print("Nickname: ");
    std::getline(std::cin, nick);
    nick = trim(nick);
    if (nick.empty()) {
        nick = "User";
    }

    std::print("Sender ID (enter to auto-generate): ");
    std::getline(std::cin, selfId);
    selfId = trim(selfId);
    if (selfId.empty()) {
        selfId = makeDefaultId();
    }

    // FIXME
    std::cout << "Starting chat as " << nick << " (" << selfId << ") on port " << kChatPort << "\n";
    std::cout << "Commands: /list, /msg <SENDER_ID> <text>, /exit\n";

    std::vector<Peer> peers;
    std::mutex peersMutex;

    UdpSocket udp;
    if (!udp.open() || !udp.bindPort(kChatPort) || !udp.enableBroadcast(true)) {
        std::cerr << "Failed to initialize UDP socket. Port may be busy.\n";
        netCleanup();
        return 1;
    }
    udp.setRecvTimeoutMs(1000);

    TcpServer server;
    if (!server.listen(kChatPort)) {
        std::cerr << "Failed to start TCP server.\n";
        udp.close();
        netCleanup();
        return 1;
    }

    std::thread udpRecvThread([&]() { udpReceiveLoop(udp, peers, peersMutex, selfId, gRunning); });
    std::thread udpBeaconThread([&]() { udpBeaconLoop(udp, selfId, nick, gRunning); });
    std::thread tcpAcceptThread([&]() { server.acceptLoop(gRunning, peers, peersMutex, selfId, nick); });

    std::string line;
    // FIXME ?
    std::cout << "> " << std::flush;
    while (gRunning.load() && std::getline(std::cin, line)) {
        line = trim(line);
        if (line.empty()) {
            std::cout << "> " << std::flush;
            continue;
        }

        if (line == "/exit") {
            gRunning.store(false);
            break;
        }

        if (line == "/list") {
            printPeers(peers, peersMutex);
            std::cout << "> " << std::flush;
            continue;
        }

        if (line.rfind("/msg ", 0) == 0) {
            // /msg <SENDER_ID> <text>
            const std::string rest = trim(line.substr(5));
            const size_t spacePos = rest.find(' ');
            if (spacePos == std::string::npos) {
                std::cout << "Usage: /msg <SENDER_ID> <text>\n> " << std::flush;
                continue;
            }

            const std::string targetId = rest.substr(0, spacePos);
            const std::string text = trim(rest.substr(spacePos + 1));
            if (targetId.empty() || text.empty()) {
                std::cout << "Usage: /msg <SENDER_ID> <text>\n> " << std::flush;
                continue;
            }

            auto peerOpt = findPeerById(peers, peersMutex, targetId);
            if (!peerOpt.has_value()) {
                std::cout << "Peer not found: " << targetId << " (use /list)\n> " << std::flush;
                continue;
            }

            const std::string msg = makeMessage("MSG", selfId, nick, text);
            if (!TcpClient::sendLine(peerOpt->ip, peerOpt->port, msg)) {
                std::cout << "Failed to send message to " << peerOpt->ip << ":" << peerOpt->port << "\n";
            } else {
                std::cout << "[SENT] to " << peerOpt->nick << " (" << peerOpt->id << ")\n";
            }
            std::cout << "> " << std::flush;
            continue;
        }

        // FIXME ?
        std::cout << "Unknown command. Use /list, /msg <SENDER_ID> <text>, /exit\n> " << std::flush;
    }

    gRunning.store(false);

    // Unblock sockets/loops.
    udp.close();
    server.close();

    if (udpBeaconThread.joinable()) {
        udpBeaconThread.join();
    }
    if (udpRecvThread.joinable()) {
        udpRecvThread.join();
    }
    if (tcpAcceptThread.joinable()) {
        tcpAcceptThread.join();
    }

    netCleanup();
    std::println("Bye...");
    return EXIT_SUCCESS;
}
