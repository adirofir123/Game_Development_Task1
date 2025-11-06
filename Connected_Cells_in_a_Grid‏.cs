int connectedCell(vector<vector<int>> matrix) {
    int n = matrix.size();
    if (n == 0) return 0;
    int m = matrix[0].size();

    int maxRegion = 0;

    int dx[8] = {-1,-1,-1, 0, 0, 1, 1, 1};
    int dy[8] = {-1, 0, 1,-1, 1,-1, 0, 1};

    for (int i = 0; i < n; ++i) {
        for (int j = 0; j < m; ++j) {

            if (matrix[i][j] == 1) {
                int regionSize = 0;
                stack<pair<int,int>> st;
                st.push({i, j});

                while (!st.empty()) {
                    auto [x, y] = st.top();
                    st.pop();

                    if (x < 0 || x >= n || y < 0 || y >= m) continue;
                    if (matrix[x][y] == 0) continue;

                    matrix[x][y] = 0; 
                    ++regionSize;

                    for (int k = 0; k < 8; ++k) {
                        int nx = x + dx[k];
                        int ny = y + dy[k];
                        if (nx >= 0 && nx < n && ny >= 0 && ny < m &&
                            matrix[nx][ny] == 1) {
                            st.push({nx, ny});
                        }
                    }
                }

                maxRegion = max(maxRegion, regionSize);
            }
        }
    }

    return maxRegion;
}