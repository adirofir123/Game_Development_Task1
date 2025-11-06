int crabGraphs(int n, int t, vector<vector<int>> graph) {

    int S = 0;
    int T = 1;
    int size = 2 * n + 2;

    vector<vector<int>> cap(size, vector<int>(size, 0));
    vector<int> degree(size, 0);

    for (const auto &e : graph) {
        int u = e[0];
        int v = e[1];

        cap[2 * u][2 * v + 1] = 1;
        degree[2 * u]++;

        cap[2 * v][2 * u + 1] = 1;
        degree[2 * v]++;
    }

    for (int v = 1; v <= n; ++v) {
        int head = 2 * v;
        int foot = 2 * v + 1;

        cap[S][head] = min(t, degree[head]);
        cap[foot][T] = 1;
    }

    int maxflow = 0;
    vector<int> parent(size);

    while (true) {
        fill(parent.begin(), parent.end(), -1);
        parent[S] = -2;

        queue<pair<int,int>> q;
        q.push(make_pair(S, INT_MAX));

        int new_flow = 0;

        while (!q.empty()) {
            int cur = q.front().first;
            int flow = q.front().second;
            q.pop();

            for (int next = 0; next < size; ++next) {
                if (parent[next] == -1 && cap[cur][next] > 0) {
                    parent[next] = cur;
                    int next_flow = min(flow, cap[cur][next]);
                    if (next == T) {
                        new_flow = next_flow;
                        break;
                    }
                    q.push(make_pair(next, next_flow));
                }
            }
            if (new_flow != 0) break;
        }

        if (new_flow == 0) break; 

        maxflow += new_flow;

        int v = T;
        while (v != S) {
            int u = parent[v];
            cap[u][v] -= new_flow;
            cap[v][u] += new_flow;
            v = u;
        }
    }

    return maxflow;
}