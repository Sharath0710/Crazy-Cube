using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField emailInputField;
    public TMP_InputField passwordInputField;
    public Button loginButton;
    public Button createAccountButton;
    private string filePath;

    [System.Serializable]
    public class User
    {
        public string email;
        public string password;
    }

    [System.Serializable]
    public class UserList
    {
        public List<User> Users = new List<User>();
    }

    private UserList userList;

    void Start()
    {
        filePath = Path.Combine(Application.streamingAssetsPath, "credentials.json");
        LoadUserData();

        loginButton.onClick.AddListener(OnLogin);
        createAccountButton.onClick.AddListener(OnCreateAccount);
    }

    void LoadUserData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            userList = JsonUtility.FromJson<UserList>(json);
        }
        else
        {
            userList = new UserList();
        }
    }

    void OnLogin()
    {
        string email = emailInputField.text;
        string password = passwordInputField.text;

        User user = userList.Users.Find(u => u.email == email);

        if (user != null && user.password == password)
        {
            Debug.Log("Login successful");
            // Proceed to the next step (e.g., load another scene)
            SceneManager.LoadScene("Main Menu");
        }
        else
        {
            Debug.Log("Login failed: Invalid credentials");
        }
    }

    void OnCreateAccount()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SignUpScene");
    }
}
