using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// �ڳ� SDK namespace �߰�
using BackEnd;

public class InitBackEnd : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var bro = Backend.Initialize(); // �ڳ� �ʱ�ȭ

        // �ڳ� �ʱ�ȭ�� ���� ���䰪
        if (bro.IsSuccess())
        {
            //������ ��� statusCode 204 Success
            Debug.Log("�ʱ�ȭ ���� : " + bro);
        }
        else
        {
            // ������ ��� statusCode 400�� ���� �߻� 
            Debug.Log("�ʱ�ȭ ���� : " + bro);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // �ڳ� �񵿱� �Լ� ��� ��, ���ξ����忡�� �ݹ��� ó�����ִ� Dispatch
        // Backend.InitializeAsync()
    }
}